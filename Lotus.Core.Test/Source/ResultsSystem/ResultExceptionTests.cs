using System;

namespace Lotus.Core.ResultsSystem
{
    /// <summary>
    /// Тесты преобразования исключений в результат операции.
    /// </summary>
    public class ResultExceptionTests
    {
        private sealed class ResultException : Exception, ILotusResultException
        {
            public ILotusResult GetResult()
            {
                return Result.NotFound;
            }
        }

        /// <summary>
        /// Тест GetResultDefault - null и ILotusResultException.
        /// </summary>
        [Fact]
        public void GetResultDefault_NullAndCustomException_ReturnExpectedResult()
        {
            var fromNull = ((Exception)null!).GetResultDefault();
            Assert.Same(Result.BadRequest, fromNull);

            var custom = new ResultException();
            Assert.Same(Result.NotFound, custom.GetResultDefault());
        }

        /// <summary>
        /// Тест GetResultDefault - стандартные исключения преобразуются в Failed.
        /// </summary>
        [Fact]
        public void GetResultDefault_StandardExceptions_ReturnFailedResult()
        {
            var argumentNull = new ArgumentNullException("id");
            var argumentNullResult = argumentNull.GetResultDefault();
            Assert.False(argumentNullResult.Succeeded);
            Assert.Equal(argumentNull.Message, argumentNullResult.Message);
            Assert.Equal(argumentNull.HResult, argumentNullResult.Code);
            Assert.Equal("id", argumentNullResult.Value);

            var outOfRange = new ArgumentOutOfRangeException("index");
            var outOfRangeResult = outOfRange.GetResultDefault();
            Assert.False(outOfRangeResult.Succeeded);
            Assert.Equal("index", outOfRangeResult.Value);

            var argument = new ArgumentException("Bad argument", "name");
            var argumentResult = argument.GetResultDefault();
            Assert.False(argumentResult.Succeeded);
            Assert.Equal("name", argumentResult.Value);

            var nullReference = new NullReferenceException("Missing");
            var nullReferenceResult = nullReference.GetResultDefault();
            Assert.False(nullReferenceResult.Succeeded);
            Assert.Equal(nullReference.Message, nullReferenceResult.Message);
            Assert.Equal(nullReference.Source ?? string.Empty, nullReferenceResult.Value);

            var generic = new InvalidOperationException("Broken");
            var genericResult = generic.GetResultDefault();
            Assert.False(genericResult.Succeeded);
            Assert.Equal("Broken", genericResult.Message);
            Assert.Equal(generic.HResult, genericResult.Code);
        }
    }
}
