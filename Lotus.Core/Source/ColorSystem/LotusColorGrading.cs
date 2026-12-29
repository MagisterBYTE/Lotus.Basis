using System;
using System.Buffers;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Lotus.Core
{
    /** \addtogroup CoreColorSystem
    *@{*/
    /// <summary>
    /// Параметры переноса цветовой палитры и тонального диапазона.
    /// </summary>
    public struct TColorGradingOptions
    {
        #region Static properties
        /// <summary>
        /// Набор параметров по умолчанию.
        /// </summary>
        public static TColorGradingOptions Default => new()
        {
            LuminanceStrength = 0.75f,
            ChromaStrength = 0.85f,
            HistogramClipLimit = 3.0f,
            GamutSoftKnee = 0.80f,
            EnableDithering = true
        };
        #endregion

        #region Fields
        /// <summary>
        /// Сила переноса кривой контраста и мягкости [0..1].
        /// </summary>
        public float LuminanceStrength;

        /// <summary>
        /// Сила переноса цветовой палитры [0..1].
        /// </summary>
        public float ChromaStrength;

        /// <summary>
        /// Ограничение пиков гистограммы для защиты от однотонных фонов.
        /// </summary>
        public float HistogramClipLimit;

        /// <summary>
        /// Порог начала мягкого сжатия насыщенности [0..1].
        /// </summary>
        public float GamutSoftKnee;

        /// <summary>
        /// Включает TPDF-дизеринг против бандинга на градиентах.
        /// </summary>
        public bool EnableDithering;
        #endregion
    }

    /// <summary>
    /// Статический класс переноса цветовой палитры в модели Oklab.
    /// </summary>
    public static class XColorGrading
    {
        #region Constants
        private const int HistBins = 1024;
        #endregion

        #region InnerTypes
        /// <summary>
        /// Матрица 2x2 для линейного преобразования цветности (a, b).
        /// </summary>
        private struct Matrix2x2
        {
            /// <summary>
            /// Элемент первой строки и первого столбца.
            /// </summary>
            public float M00;

            /// <summary>
            /// Элемент первой строки и второго столбца.
            /// </summary>
            public float M01;

            /// <summary>
            /// Элемент второй строки и первого столбца.
            /// </summary>
            public float M10;

            /// <summary>
            /// Элемент второй строки и второго столбца.
            /// </summary>
            public float M11;

            /// <summary>
            /// Конструктор инициализирует матрицу указанными элементами.
            /// </summary>
            /// <param name="m00">Элемент первой строки и первого столбца.</param>
            /// <param name="m01">Элемент первой строки и второго столбца.</param>
            /// <param name="m10">Элемент второй строки и первого столбца.</param>
            /// <param name="m11">Элемент второй строки и второго столбца.</param>
            public Matrix2x2(float m00, float m01, float m10, float m11)
            {
                M00 = m00;
                M01 = m01;
                M10 = m10;
                M11 = m11;
            }

            /// <summary>
            /// Умножает матрицу на вектор.
            /// </summary>
            /// <param name="v">Исходный вектор.</param>
            /// <returns>Результирующий вектор.</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public readonly Vector2 Multiply(Vector2 v)
            {
                return new Vector2(
                    (M00 * v.X) + (M01 * v.Y),
                    (M10 * v.X) + (M11 * v.Y));
            }

            /// <summary>
            /// Умножает две матрицы.
            /// </summary>
            /// <param name="a">Левая матрица.</param>
            /// <param name="b">Правая матрица.</param>
            /// <returns>Произведение матриц.</returns>
            public static Matrix2x2 Multiply(Matrix2x2 a, Matrix2x2 b)
            {
                return new Matrix2x2(
                    (a.M00 * b.M00) + (a.M01 * b.M10),
                    (a.M00 * b.M01) + (a.M01 * b.M11),
                    (a.M10 * b.M00) + (a.M11 * b.M10),
                    (a.M10 * b.M01) + (a.M11 * b.M11));
            }

            /// <summary>
            /// Вычисляет симметричный квадратный корень или обратный квадратный корень положительно полуопределенной матрицы 2x2.
            /// </summary>
            /// <param name="m">Исходная матрица.</param>
            /// <param name="inverse">Вычислять обратный квадратный корень.</param>
            /// <returns>Результирующая матрица.</returns>
            public static Matrix2x2 SymmetricSqrt(Matrix2x2 m, bool inverse)
            {
                const float eps = 1e-6f;
                var a = m.M00 + eps;
                var b = m.M01;
                var d = m.M11 + eps;
                var trace = a + d;
                var det = (a * d) - (b * b);
                var disc = MathF.Sqrt(MathF.Max(0f, (trace * trace * 0.25f) - det));
                var l1 = MathF.Max(eps, (trace * 0.5f) + disc);
                var l2 = MathF.Max(eps, (trace * 0.5f) - disc);
                var s1 = inverse ? 1f / MathF.Sqrt(l1) : MathF.Sqrt(l1);
                var s2 = inverse ? 1f / MathF.Sqrt(l2) : MathF.Sqrt(l2);
                if (MathF.Abs(b) < 1e-8f)
                {
                    return new Matrix2x2(s1, 0f, 0f, s2);
                }

                var v1 = Vector2.Normalize(new Vector2(l1 - d, b));
                var v2 = new Vector2(-v1.Y, v1.X);
                return new Matrix2x2(
                    (s1 * v1.X * v1.X) + (s2 * v2.X * v2.X),
                    (s1 * v1.X * v1.Y) + (s2 * v2.X * v2.Y),
                    (s1 * v1.Y * v1.X) + (s2 * v2.Y * v2.X),
                    (s1 * v1.Y * v1.Y) + (s2 * v2.Y * v2.Y));
            }
        }
        #endregion

        #region Static methods
        /// <summary>
        /// Переносит цветовую палитру и тональный диапазон с референсной поверхности на целевую.
        /// </summary>
        /// <param name="target">Целевая поверхность.</param>
        /// <param name="reference">Референсная поверхность.</param>
        /// <param name="destination">Поверхность для записи результата.</param>
        /// <exception cref="ArgumentNullException">Возникает, если одна из поверхностей равна null.</exception>
        /// <exception cref="ArgumentException">Возникает, если поверхность назначения меньше целевой.</exception>
        public static void Apply(SurfaceColor target, SurfaceColor reference, SurfaceColor destination)
        {
            Apply(target, reference, destination, TColorGradingOptions.Default);
        }

        /// <summary>
        /// Переносит цветовую палитру и тональный диапазон с референсной поверхности на целевую.
        /// </summary>
        /// <param name="target">Целевая поверхность.</param>
        /// <param name="reference">Референсная поверхность.</param>
        /// <param name="destination">Поверхность для записи результата.</param>
        /// <param name="options">Параметры переноса.</param>
        /// <exception cref="ArgumentNullException">Возникает, если одна из поверхностей равна null.</exception>
        /// <exception cref="ArgumentException">Возникает, если поверхность назначения меньше целевой.</exception>
        public static void Apply(SurfaceColor target, SurfaceColor reference, SurfaceColor destination, TColorGradingOptions options)
        {
            ArgumentNullException.ThrowIfNull(target);
            ArgumentNullException.ThrowIfNull(reference);
            ArgumentNullException.ThrowIfNull(destination);

            if (destination.Count < target.Count)
            {
                throw new ArgumentException($"Размер целевой поверхности ({destination.Count}) меньше требуемого ({target.Count}).", nameof(destination));
            }

            Apply(target.AsSpan(), reference.AsSpan(), destination.AsSpan(), options);
        }

        /// <summary>
        /// Переносит цветовую палитру и тональный диапазон с референсного изображения на целевое.
        /// </summary>
        /// <param name="target">Целевые пиксели.</param>
        /// <param name="reference">Референсные пиксели.</param>
        /// <param name="destination">Буфер для записи результата.</param>
        /// <exception cref="ArgumentException">Возникает, если буфер назначения меньше целевого набора пикселей.</exception>
        public static void Apply(ReadOnlySpan<TColor> target, ReadOnlySpan<TColor> reference, Span<TColor> destination)
        {
            Apply(target, reference, destination, TColorGradingOptions.Default);
        }

        /// <summary>
        /// Переносит цветовую палитру и тональный диапазон с референсного изображения на целевое.
        /// Работает напрямую со <see cref="Span{TColor}"/> без лишних аллокаций результата.
        /// </summary>
        /// <param name="target">Целевые пиксели.</param>
        /// <param name="reference">Референсные пиксели.</param>
        /// <param name="destination">Буфер для записи результата.</param>
        /// <param name="options">Параметры переноса.</param>
        /// <exception cref="ArgumentException">Возникает, если буфер назначения меньше целевого набора пикселей.</exception>
        public static void Apply(
            ReadOnlySpan<TColor> target,
            ReadOnlySpan<TColor> reference,
            Span<TColor> destination,
            TColorGradingOptions options)
        {
            if (destination.Length < target.Length)
            {
                throw new ArgumentException($"Размер целевого буфера ({destination.Length}) меньше требуемого ({target.Length}).", nameof(destination));
            }

            if (target.IsEmpty || reference.IsEmpty)
            {
                return;
            }

            var targetLab = ArrayPool<TOklabColor>.Shared.Rent(target.Length);
            var refLab = ArrayPool<TOklabColor>.Shared.Rent(reference.Length);

            try
            {
                var targetSpan = targetLab.AsSpan(0, target.Length);
                var refSpan = refLab.AsSpan(0, reference.Length);

                ConvertToOklab(target, targetSpan);
                ConvertToOklab(reference, refSpan);

                Span<float> luminanceLut = stackalloc float[HistBins];
                BuildMatchedLuminanceLut(targetSpan, refSpan, options.HistogramClipLimit, luminanceLut);

                ComputeAbTransform(
                    targetSpan,
                    refSpan,
                    out var meanTarget,
                    out var meanRef,
                    out var transformAb);

                var rngState = 0x9E3779B9u;
                var lAlpha = Math.Clamp(options.LuminanceStrength, 0f, 1f);
                var cAlpha = Math.Clamp(options.ChromaStrength, 0f, 1f);
                var knee = Math.Clamp(options.GamutSoftKnee, 0.1f, 0.99f);

                for (var i = 0; i < targetSpan.Length; i++)
                {
                    var px = targetSpan[i];

                    var matchedL = SampleLutLinear(luminanceLut, px.L);
                    var outL = float.Lerp(px.L, matchedL, lAlpha);

                    var ab = new Vector2(px.A, px.B);
                    var mappedAb = transformAb.Multiply(ab - meanTarget) + meanRef;
                    var outAb = Vector2.Lerp(ab, mappedAb, cAlpha);

                    var mappedLab = ClampToSrgbGamutSoft(new TOklabColor(outL, outAb.X, outAb.Y), knee);
                    destination[i] = OklabToColor(mappedLab, target[i].A, options.EnableDithering, ref rngState);
                }
            }
            finally
            {
                ArrayPool<TOklabColor>.Shared.Return(targetLab);
                ArrayPool<TOklabColor>.Shared.Return(refLab);
            }
        }
        #endregion

        #region Conversion methods
        /// <summary>
        /// Преобразует набор цветов RGBA в модель Oklab.
        /// </summary>
        /// <param name="src">Исходные цвета.</param>
        /// <param name="dst">Буфер для записи цветов Oklab.</param>
        private static void ConvertToOklab(ReadOnlySpan<TColor> src, Span<TOklabColor> dst)
        {
            for (var i = 0; i < src.Length; i++)
            {
                dst[i] = src[i].ToOklab();
            }
        }

        /// <summary>
        /// Преобразует цвет Oklab в RGBA с сохранением альфа-канала и опциональным дизерингом.
        /// </summary>
        /// <param name="color">Цвет в модели Oklab.</param>
        /// <param name="alpha">Альфа-компонента результата.</param>
        /// <param name="dither">Добавлять ли TPDF-дизеринг.</param>
        /// <param name="rngState">Состояние генератора шума.</param>
        /// <returns>Цвет в формате RGBA.</returns>
        private static TColor OklabToColor(TOklabColor color, byte alpha, bool dither, ref uint rngState)
        {
            color.ToSrgb(out float red, out float green, out float blue);

            if (dither)
            {
                var noise = (NextFloat(ref rngState) + NextFloat(ref rngState) - 1.0f) * (1.0f / 255.0f);
                red += noise;
                green += noise;
                blue += noise;
            }

            return new TColor(TColor.ToByte(red), TColor.ToByte(green), TColor.ToByte(blue), alpha);
        }

        /// <summary>
        /// Возвращает следующее псевдослучайное значение в диапазоне [0..1).
        /// </summary>
        /// <param name="state">Состояние генератора Xorshift32.</param>
        /// <returns>Псевдослучайное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static float NextFloat(ref uint state)
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            return (state >> 8) * (1.0f / 16777216.0f);
        }
        #endregion

        #region Luminance matching
        /// <summary>
        /// Строит таблицу сопоставления светлоты по сглаженным CDF целевого и референсного изображений.
        /// </summary>
        /// <param name="target">Целевые цвета Oklab.</param>
        /// <param name="reference">Референсные цвета Oklab.</param>
        /// <param name="clipLimit">Ограничение пиков гистограммы.</param>
        /// <param name="lut">Таблица сопоставления светлоты.</param>
        private static void BuildMatchedLuminanceLut(
            ReadOnlySpan<TOklabColor> target,
            ReadOnlySpan<TOklabColor> reference,
            float clipLimit,
            Span<float> lut)
        {
            Span<float> cdfTarget = stackalloc float[HistBins];
            Span<float> cdfRef = stackalloc float[HistBins];

            ComputeSmoothedCdf(target, clipLimit, cdfTarget);
            ComputeSmoothedCdf(reference, clipLimit, cdfRef);

            var refIdx = 0;
            for (var i = 0; i < HistBins; i++)
            {
                var p = cdfTarget[i];
                while (refIdx < HistBins - 1 && cdfRef[refIdx] < p)
                {
                    refIdx++;
                }

                if (refIdx == 0)
                {
                    lut[i] = 0f;
                }
                else
                {
                    var p0 = cdfRef[refIdx - 1];
                    var p1 = cdfRef[refIdx];
                    var denom = p1 - p0;
                    var frac = denom > 1e-7f ? (p - p0) / denom : 0f;
                    lut[i] = ((refIdx - 1) + frac) / (HistBins - 1);
                }
            }
        }

        /// <summary>
        /// Вычисляет сглаженную накопительную гистограмму светлоты.
        /// </summary>
        /// <param name="pixels">Набор цветов Oklab.</param>
        /// <param name="clipLimitMultiplier">Множитель ограничения пиков гистограммы.</param>
        /// <param name="cdf">Буфер для записи нормализованной CDF.</param>
        private static void ComputeSmoothedCdf(ReadOnlySpan<TOklabColor> pixels, float clipLimitMultiplier, Span<float> cdf)
        {
            Span<float> hist = stackalloc float[HistBins];
            hist.Clear();

            const float scale = HistBins - 1;
            for (var i = 0; i < pixels.Length; i++)
            {
                var bin = (int)Math.Clamp((pixels[i].L * scale) + 0.5f, 0f, scale);
                hist[bin] += 1f;
            }

            var avgBin = (float)pixels.Length / HistBins;
            var limit = Math.Max(1f, avgBin * clipLimitMultiplier);
            var excess = 0f;
            for (var i = 0; i < HistBins; i++)
            {
                if (hist[i] > limit)
                {
                    excess += hist[i] - limit;
                    hist[i] = limit;
                }
            }

            var redist = excess / HistBins;
            var epsilon = Math.Max(1e-3f, avgBin * 0.02f);
            for (var i = 0; i < HistBins; i++)
            {
                hist[i] += redist + epsilon;
            }

            Span<float> temp = stackalloc float[HistBins];
            for (var pass = 0; pass < 2; pass++)
            {
                temp[0] = ((hist[0] * 3f) + hist[1]) * 0.25f;
                for (var i = 1; i < HistBins - 1; i++)
                {
                    temp[i] = (hist[i - 1] + (2f * hist[i]) + hist[i + 1]) * 0.25f;
                }

                temp[HistBins - 1] = (hist[HistBins - 2] + (hist[HistBins - 1] * 3f)) * 0.25f;
                temp.CopyTo(hist);
            }

            var sum = 0f;
            for (var i = 0; i < HistBins; i++)
            {
                sum += hist[i];
                cdf[i] = sum;
            }

            var invSum = 1f / sum;
            for (var i = 0; i < HistBins; i++)
            {
                cdf[i] *= invSum;
            }
        }

        /// <summary>
        /// Выполняет линейную выборку значения из таблицы по нормализованной светлоте.
        /// </summary>
        /// <param name="lut">Таблица значений.</param>
        /// <param name="lightness">Светлота [0..1].</param>
        /// <returns>Интерполированное значение таблицы.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static float SampleLutLinear(ReadOnlySpan<float> lut, float lightness)
        {
            var pos = Math.Clamp(lightness, 0f, 1f) * (HistBins - 1);
            var i0 = (int)pos;
            var i1 = Math.Min(i0 + 1, HistBins - 1);
            var t = pos - i0;
            return float.Lerp(lut[i0], lut[i1], t);
        }
        #endregion

        #region Chroma transform
        /// <summary>
        /// Вычисляет линейное преобразование цветности по статистике целевого и референсного изображений.
        /// </summary>
        /// <param name="target">Целевые цвета Oklab.</param>
        /// <param name="reference">Референсные цвета Oklab.</param>
        /// <param name="meanTarget">Среднее значение цветности целевого изображения.</param>
        /// <param name="meanRef">Среднее значение цветности референсного изображения.</param>
        /// <param name="transform">Матрица преобразования цветности.</param>
        private static void ComputeAbTransform(
            ReadOnlySpan<TOklabColor> target,
            ReadOnlySpan<TOklabColor> reference,
            out Vector2 meanTarget,
            out Vector2 meanRef,
            out Matrix2x2 transform)
        {
            ComputeMeanAndCovariance(target, out meanTarget, out var covTarget);
            ComputeMeanAndCovariance(reference, out meanRef, out var covRef);

            var ctSqrt = Matrix2x2.SymmetricSqrt(covTarget, inverse: false);
            var ctInvSqrt = Matrix2x2.SymmetricSqrt(covTarget, inverse: true);
            var inner = Matrix2x2.Multiply(Matrix2x2.Multiply(ctSqrt, covRef), ctSqrt);
            var innerSqrt = Matrix2x2.SymmetricSqrt(inner, inverse: false);
            transform = Matrix2x2.Multiply(Matrix2x2.Multiply(ctInvSqrt, innerSqrt), ctInvSqrt);
        }

        /// <summary>
        /// Вычисляет среднее значение и ковариацию компонент цветности A и B.
        /// </summary>
        /// <param name="pixels">Набор цветов Oklab.</param>
        /// <param name="mean">Среднее значение цветности.</param>
        /// <param name="cov">Ковариационная матрица цветности.</param>
        private static void ComputeMeanAndCovariance(
            ReadOnlySpan<TOklabColor> pixels,
            out Vector2 mean,
            out Matrix2x2 cov)
        {
            double sumA = 0;
            double sumB = 0;
            for (var i = 0; i < pixels.Length; i++)
            {
                sumA += pixels[i].A;
                sumB += pixels[i].B;
            }

            var meanA = (float)(sumA / pixels.Length);
            var meanB = (float)(sumB / pixels.Length);
            mean = new Vector2(meanA, meanB);

            double c00 = 0;
            double c01 = 0;
            double c11 = 0;
            for (var i = 0; i < pixels.Length; i++)
            {
                var da = pixels[i].A - meanA;
                var db = pixels[i].B - meanB;
                c00 += da * da;
                c01 += da * db;
                c11 += db * db;
            }

            var invN = 1.0 / Math.Max(1, pixels.Length - 1);
            cov = new Matrix2x2(
                (float)(c00 * invN),
                (float)(c01 * invN),
                (float)(c01 * invN),
                (float)(c11 * invN));
        }
        #endregion

        #region Gamut mapping
        /// <summary>
        /// Мягко укладывает цвет Oklab в цветовой охват sRGB со сжатием насыщенности.
        /// </summary>
        /// <param name="color">Исходный цвет Oklab.</param>
        /// <param name="kneeRatio">Порог начала мягкого сжатия насыщенности.</param>
        /// <returns>Цвет после укладки в охват sRGB.</returns>
        private static TOklabColor ClampToSrgbGamutSoft(TOklabColor color, float kneeRatio)
        {
            var lightness = Math.Clamp(color.L, 0f, 1f);
            var chroma = color.GetChroma();
            if (chroma < 1e-6f)
            {
                return new TOklabColor(lightness, 0f, 0f);
            }

            var invChroma = 1f / chroma;
            var dirA = color.A * invChroma;
            var dirB = color.B * invChroma;

            var low = 0f;
            var high = Math.Max(chroma, 0.4f);
            for (var iter = 0; iter < 8; iter++)
            {
                var mid = (low + high) * 0.5f;
                var sample = new TOklabColor(lightness, dirA * mid, dirB * mid);
                if (sample.IsInSrgbGamut())
                {
                    low = mid;
                }
                else
                {
                    high = mid;
                }
            }

            var cMax = low;
            var threshold = cMax * kneeRatio;
            if (chroma <= threshold)
            {
                return new TOklabColor(lightness, color.A, color.B);
            }

            var range = cMax - threshold;
            var compressedChroma = range > 1e-6f
                ? threshold + (range * MathF.Tanh((chroma - threshold) / range))
                : cMax;
            return new TOklabColor(lightness, dirA * compressedChroma, dirB * compressedChroma);
        }
        #endregion
    }
    /**@}*/
}
