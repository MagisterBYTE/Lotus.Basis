using System;
using System.Net;

namespace Lotus.Core.ResultsSystem
{
    /// <summary>
    /// Тесты API ResultsSystem: фабрики, типизированный результат, From и функциональные методы.
    /// </summary>
    public class ResultTests
    {
        /// <summary>
        /// Тест Result - фабрики Succeed/Failed без HTTP-кода.
        /// </summary>
        [Fact]
        public void Result_Factories_SetStatusAndPayload()
        {
            var succeededByCode = Result.Succeed(200, "Data");
            Assert.True(succeededByCode.Succeeded);
            Assert.Equal(200, succeededByCode.Code);
            Assert.Equal("Data", succeededByCode.Value);
            Assert.Equal(string.Empty, succeededByCode.Message);

            var failedByCode = Result.Failed(500, "Error");
            Assert.False(failedByCode.Succeeded);
            Assert.True(failedByCode.Fail);
            Assert.Equal("Error", failedByCode.Message);
            Assert.Equal(500, failedByCode.Code);
            Assert.Equal("Error", failedByCode.Value);

            var succeededHttp = Result.Succeed(HttpStatusCode.OK, "Created", 201, "Item");
            Assert.True(succeededHttp.Succeeded);
            Assert.Equal(HttpStatusCode.OK, succeededHttp.HttpCode);
            Assert.Equal("Created", succeededHttp.Message);
            Assert.Equal(201, succeededHttp.Code);
            Assert.Equal("Item", succeededHttp.Value);
        }

        /// <summary>
        /// Тест Result - асинхронные фабрики SucceedAsync/FailedAsync.
        /// </summary>
        [Fact]
        public async System.Threading.Tasks.Task Result_AsyncFactories_ReturnCompletedResults()
        {
            var succeeded = await Result.SucceedAsync("Done", 200, "Payload");
            Assert.True(succeeded.Succeeded);
            Assert.Equal("Done", succeeded.Message);
            Assert.Equal(200, succeeded.Code);
            Assert.Equal("Payload", succeeded.Value);

            var failed = await Result.FailedAsync(HttpStatusCode.BadRequest, "Invalid", 400, null);
            Assert.False(failed.Succeeded);
            Assert.Equal(HttpStatusCode.BadRequest, failed.HttpCode);
            Assert.Equal("Invalid", failed.Message);
            Assert.Equal(400, failed.Code);
        }

        /// <summary>
        /// Тест Result - изменение свойств обычного экземпляра и нормализация Message.
        /// </summary>
        [Fact]
        public void Result_MutableInstance_UpdatesProperties()
        {
            var result = new Result();
            Assert.False(result.Succeeded);
            Assert.True(result.Fail);

            result.Succeeded = true;
            result.Code = 12;
            result.HttpCode = HttpStatusCode.Accepted;
            result.Message = null!;
            result.Value = "Updated";

            Assert.True(result.Succeeded);
            Assert.Equal(12, result.Code);
            Assert.Equal(HttpStatusCode.Accepted, result.HttpCode);
            Assert.Equal(string.Empty, result.Message);
            Assert.Equal("Updated", result.Value);
        }

        /// <summary>
        /// Тест Result.OnSuccess/OnFailure - колбэки вызываются только для своего статуса.
        /// </summary>
        [Fact]
        public void Result_OnSuccessAndOnFailure_InvokeOnlyMatchingBranch()
        {
            var successCalls = 0;
            var failureCalls = 0;
            Result? failureResult = null;

            var succeeded = Result.Succeed("Ok");
            var returnedSuccess = succeeded
                .OnSuccess(() => successCalls++)
                .OnFailure(_ => failureCalls++);

            Assert.Same(succeeded, returnedSuccess);
            Assert.Equal(1, successCalls);
            Assert.Equal(0, failureCalls);

            var failed = Result.Failed("Boom", 500);
            var returnedFailure = failed
                .OnSuccess(() => successCalls++)
                .OnFailure(result =>
                {
                    failureCalls++;
                    failureResult = result;
                });

            Assert.Same(failed, returnedFailure);
            Assert.Equal(1, successCalls);
            Assert.Equal(1, failureCalls);
            Assert.Same(failed, failureResult);

            failed.OnSuccess(null!).OnFailure(null!);
            Assert.Equal(1, successCalls);
            Assert.Equal(1, failureCalls);
        }

        /// <summary>
        /// Тест Result.Match - выбор ветки и проверка обязательных колбэков.
        /// </summary>
        [Fact]
        public void Result_Match_SelectsBranchAndValidatesCallbacks()
        {
            var successValue = Result.Succeed().Match(() => "ok", _ => "fail");
            var failureValue = Result.Failed("Nope").Match(() => "ok", result => result.Message);

            Assert.Equal("ok", successValue);
            Assert.Equal("Nope", failureValue);

            var result = Result.Succeed();
            var successException = Assert.Throws<ArgumentNullException>(() => result.Match<int>(null!, _ => 0));
            var failureException = Assert.Throws<ArgumentNullException>(() => result.Match(() => 1, null!));

            Assert.Equal("onSuccess", successException.ParamName);
            Assert.Equal("onFailure", failureException.ParamName);
        }

        /// <summary>
        /// Тест Result.Map - успех преобразуется в Result&lt;TOut&gt;, ошибка сохраняет метаданные.
        /// </summary>
        [Fact]
        public void Result_Map_CreatesTypedResult()
        {
            var mapped = Result.Succeed(HttpStatusCode.OK, "Mapped", 200).Map(() => 42);

            Assert.True(mapped.Succeeded);
            Assert.Equal(42, mapped.Value);
            Assert.Equal("Mapped", mapped.Message);
            Assert.Equal(200, mapped.Code);
            Assert.Equal(HttpStatusCode.OK, mapped.HttpCode);

            var failed = Result.Failed(HttpStatusCode.NotFound, "Missing", 404).Map(() => 1);
            Assert.False(failed.Succeeded);
            Assert.Equal(0, failed.Value);
            Assert.Equal("Missing", failed.Message);
            Assert.Equal(404, failed.Code);
            Assert.Equal(HttpStatusCode.NotFound, failed.HttpCode);

            var exception = Assert.Throws<ArgumentNullException>(() => Result.Succeed().Map<int>(null!));
            Assert.Equal("mapper", exception.ParamName);
        }

        /// <summary>
        /// Тест Result&lt;TValue&gt; - фабрики, типизированное Value и предопределенные экземпляры.
        /// </summary>
        [Fact]
        public void ResultTValue_FactoriesAndPredefinedResults_WorkCorrectly()
        {
            var succeeded = Result<int>.Succeed(7);
            Assert.True(succeeded.Succeeded);
            Assert.Equal(7, succeeded.Value);

            var succeededByCode = Result<string>.Succeed(201, "Item");
            Assert.True(succeededByCode.Succeeded);
            Assert.Equal(201, succeededByCode.Code);
            Assert.Equal("Item", succeededByCode.Value);

            var failed = Result<int>.Failed(HttpStatusCode.Forbidden, "Denied", 403, 0);
            Assert.False(failed.Succeeded);
            Assert.Equal(HttpStatusCode.Forbidden, failed.HttpCode);
            Assert.Equal("Denied", failed.Message);
            Assert.Equal(403, failed.Code);

            Assert.True(Result<int>.Ok.Succeeded);
            Assert.False(Result<int>.Error.Succeeded);
            Assert.Equal(HttpStatusCode.BadRequest, Result<int>.BadRequest.HttpCode);
            Assert.Equal(HttpStatusCode.NotFound, Result<int>.NotFound.HttpCode);
            Assert.Equal(HttpStatusCode.Conflict, Result<int>.Conflict.HttpCode);
            Assert.Equal(HttpStatusCode.Unauthorized, Result<int>.Unauthorized.HttpCode);
            Assert.Equal(HttpStatusCode.Forbidden, Result<int>.Forbidden.HttpCode);

            Assert.Throws<InvalidOperationException>(() => Result<int>.Ok.Value = 1);
        }

        /// <summary>
        /// Тест Result&lt;TValue&gt; - асинхронные фабрики и неявное преобразование из значения.
        /// </summary>
        [Fact]
        public async System.Threading.Tasks.Task ResultTValue_AsyncFactoriesAndImplicitConversion_WorkCorrectly()
        {
            var succeeded = await Result<string>.SucceedAsync("Ready");
            Assert.True(succeeded.Succeeded);
            Assert.Equal("Ready", succeeded.Value);

            var failed = await Result<string>.FailedAsync("Broken", 500, "partial");
            Assert.False(failed.Succeeded);
            Assert.Equal("Broken", failed.Message);
            Assert.Equal(500, failed.Code);
            Assert.Equal("partial", failed.Value);

            Result<int> converted = 15;
            Assert.True(converted.Succeeded);
            Assert.Equal(15, converted.Value);
        }

        /// <summary>
        /// Тест Result&lt;TValue&gt;.Value - типизированный getter/setter синхронизирован с базовым Value.
        /// </summary>
        [Fact]
        public void ResultTValue_Value_IsSynchronizedWithBaseValue()
        {
            var result = Result<string>.Succeed("Text");
            Result untyped = result;

            Assert.Equal("Text", untyped.Value);

            result.Value = "Changed";
            Assert.Equal("Changed", result.Value);
            Assert.Equal("Changed", untyped.Value);

            untyped.Value = 10;
            Assert.Null(result.Value);
            Assert.Equal(10, untyped.Value);
        }

        /// <summary>
        /// Тест Result&lt;TValue&gt;.From - преобразование null, совместимого и несовместимого значения.
        /// </summary>
        [Fact]
        public void ResultTValue_From_ConvertsUntypedResult()
        {
            var fromNull = Result<int>.From(null);
            Assert.False(fromNull.Succeeded);
            Assert.Same(Result<int>.Error, fromNull);

            var source = Result.Succeed(HttpStatusCode.OK, "Loaded", 200, "Payload");
            var typedString = Result<string>.From(source);
            Assert.True(typedString.Succeeded);
            Assert.Equal("Payload", typedString.Value);
            Assert.Equal("Loaded", typedString.Message);
            Assert.Equal(200, typedString.Code);
            Assert.Equal(HttpStatusCode.OK, typedString.HttpCode);

            var typedInt = Result<int>.From(source);
            Assert.True(typedInt.Succeeded);
            Assert.Equal(0, typedInt.Value);

            var failed = Result<string>.From(Result.Failed("Broken", 500, "Payload"));
            Assert.False(failed.Succeeded);
            Assert.Equal("Broken", failed.Message);
            Assert.Equal(500, failed.Code);
            Assert.Equal("Payload", failed.Value);
        }

        /// <summary>
        /// Тест Result&lt;TValue&gt;.Clone - копия сохраняет статус и типизированное значение.
        /// </summary>
        [Fact]
        public void ResultTValue_Clone_CreatesCorrectCopy()
        {
            var original = Result<int>.Succeed(HttpStatusCode.OK, "Clone", 200, 9);
            var cloned = (Result<int>)original.Clone();

            Assert.NotSame(original, cloned);
            Assert.Equal(original.Succeeded, cloned.Succeeded);
            Assert.Equal(original.Message, cloned.Message);
            Assert.Equal(original.Code, cloned.Code);
            Assert.Equal(original.HttpCode, cloned.HttpCode);
            Assert.Equal(original.Value, cloned.Value);

            cloned.Value = 11;
            Assert.Equal(9, original.Value);
            Assert.Equal(11, cloned.Value);
        }

        /// <summary>
        /// Тест Result&lt;TValue&gt;.OnSuccess/OnFailure - в успехе передается типизированное значение.
        /// </summary>
        [Fact]
        public void ResultTValue_OnSuccessAndOnFailure_PassTypedState()
        {
            int? successValue = null;
            Result<int>? failureResult = null;

            var succeeded = Result<int>.Succeed(21);
            var returnedSuccess = succeeded.OnSuccess(value => successValue = value);
            Assert.Same(succeeded, returnedSuccess);
            Assert.Equal(21, successValue);

            var failed = Result<int>.Failed("Missing", 404);
            var returnedFailure = failed
                .OnSuccess(_ => successValue = -1)
                .OnFailure(result => failureResult = result);

            Assert.Same(failed, returnedFailure);
            Assert.Equal(21, successValue);
            Assert.Same(failed, failureResult);
        }

        /// <summary>
        /// Тест Result&lt;TValue&gt;.Match - успех получает значение, ошибка получает результат.
        /// </summary>
        [Fact]
        public void ResultTValue_Match_SelectsBranchAndValidatesCallbacks()
        {
            var successValue = Result<int>.Succeed(5).Match(value => value * 2, _ => -1);
            var failureValue = Result<int>.Failed("Nope", 500).Match(value => value, result => result.Code ?? -1);

            Assert.Equal(10, successValue);
            Assert.Equal(500, failureValue);

            var result = Result<int>.Succeed(1);
            var successException = Assert.Throws<ArgumentNullException>(() => result.Match<int>(null!, _ => 0));
            var failureException = Assert.Throws<ArgumentNullException>(() => result.Match(value => value, null!));

            Assert.Equal("onSuccess", successException.ParamName);
            Assert.Equal("onFailure", failureException.ParamName);
        }

        /// <summary>
        /// Тест Result&lt;TValue&gt;.Map - преобразование значения и сохранение ошибки.
        /// </summary>
        [Fact]
        public void ResultTValue_Map_TransformsValueOrPreservesFailure()
        {
            var mapped = Result<int>.Succeed(HttpStatusCode.OK, "Mapped", 200, 4)
                .Map(value => $"value:{value}");

            Assert.True(mapped.Succeeded);
            Assert.Equal("value:4", mapped.Value);
            Assert.Equal("Mapped", mapped.Message);
            Assert.Equal(200, mapped.Code);
            Assert.Equal(HttpStatusCode.OK, mapped.HttpCode);

            var failed = Result<int>.Failed(HttpStatusCode.Conflict, "Busy", 409)
                .Map(value => $"value:{value}");

            Assert.False(failed.Succeeded);
            Assert.Null(failed.Value);
            Assert.Equal("Busy", failed.Message);
            Assert.Equal(409, failed.Code);
            Assert.Equal(HttpStatusCode.Conflict, failed.HttpCode);

            var exception = Assert.Throws<ArgumentNullException>(() => Result<int>.Succeed(1).Map<string>(null!));
            Assert.Equal("mapper", exception.ParamName);
        }

        /// <summary>
        /// Тест Result&lt;TValue&gt;.Bind - успешная цепочка и проброс исходной ошибки.
        /// </summary>
        [Fact]
        public void ResultTValue_Bind_ChainsSuccessOrPreservesFailure()
        {
            var bound = Result<int>.Succeed(3)
                .Bind(value => Result<string>.Succeed($"n:{value}"));

            Assert.True(bound.Succeeded);
            Assert.Equal("n:3", bound.Value);

            var chainedFailure = Result<int>.Succeed(3)
                .Bind(_ => Result<string>.Failed(HttpStatusCode.NotFound, "Gone", 404));

            Assert.False(chainedFailure.Succeeded);
            Assert.Equal("Gone", chainedFailure.Message);
            Assert.Equal(404, chainedFailure.Code);
            Assert.Equal(HttpStatusCode.NotFound, chainedFailure.HttpCode);

            var preserved = Result<int>.Failed(HttpStatusCode.Unauthorized, "Auth", 401)
                .Bind(_ => Result<string>.Succeed("should-not-run"));

            Assert.False(preserved.Succeeded);
            Assert.Null(preserved.Value);
            Assert.Equal("Auth", preserved.Message);
            Assert.Equal(401, preserved.Code);
            Assert.Equal(HttpStatusCode.Unauthorized, preserved.HttpCode);

            var exception = Assert.Throws<ArgumentNullException>(() => Result<int>.Succeed(1).Bind<string>(null!));
            Assert.Equal("binder", exception.ParamName);
        }
    }
}
