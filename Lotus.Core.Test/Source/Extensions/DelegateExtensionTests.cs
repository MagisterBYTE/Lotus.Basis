using System;
using System.Collections.Generic;


namespace Lotus.Core.Extensions
{
    public class DelegateExtensionTests
    {
        private delegate int CustomCalcDelegate(int a, int b);

        private sealed class Receiver
        {
            public int CallCount { get; private set; }
            public void Handle() => CallCount++;
            public void HandleOther() => CallCount += 10;
        }

        #region HasHandler & GetHandlerCount Tests
        [Fact]
        public void HasHandler_NullSourceOrHandler_ReturnsFalse()
        {
            Action? empty = null;
            Action handler = () => { };

            Assert.False(empty.HasHandler(handler));
            Assert.False(handler.HasHandler(null));
            Assert.False(empty.HasHandler(null));
        }

        [Fact]
        public void HasHandler_SingleAndMulticastDelegates_DetectsHandlersAccurately()
        {
            var receiver = new Receiver();
            Action h1 = receiver.Handle;
            Action h2 = receiver.HandleOther;
            Action h3 = () => { };

            Action? chain = null;
            chain += h1;
            Assert.True(chain.HasHandler(h1));
            Assert.False(chain.HasHandler(h2));

            chain += h2;
            Assert.True(chain.HasHandler(h1));
            Assert.True(chain.HasHandler(h2));
            Assert.False(chain.HasHandler(h3));
        }

        [Fact]
        public void HasHandler_SupportsCustomAndGenericDelegates()
        {
            Action<int>? intAction = null;
            Action<int> sub1 = _ => { };
            Action<int> sub2 = _ => { };

            intAction += sub1;
            Assert.True(intAction.HasHandler(sub1));
            Assert.False(intAction.HasHandler(sub2));

            CustomCalcDelegate? calc = null;
            CustomCalcDelegate add = (a, b) => a + b;
            CustomCalcDelegate mul = (a, b) => a * b;

            calc += add;
            Assert.True(calc.HasHandler(add));
            Assert.False(calc.HasHandler(mul));
        }

        [Fact]
        public void GetHandlerCount_ReturnsExactSubscriberCount()
        {
            Action? chain = null;
            Assert.Equal(0, chain.GetHandlerCount());

            Action h1 = () => { };
            Action h2 = () => { };

            chain += h1;
            Assert.Equal(1, chain.GetHandlerCount());

            chain += h2;
            chain += h1;
            Assert.Equal(3, chain.GetHandlerCount());
        }
        #endregion

        #region AddUnique & RemoveAll Tests
        [Fact]
        public void AddUnique_PreventsDuplicateSubscriptions()
        {
            var receiver = new Receiver();
            Action h1 = receiver.Handle;
            Action h2 = receiver.HandleOther;

            Action? chain = null;
            chain = chain.AddUnique(null);
            Assert.Null(chain);

            chain = chain.AddUnique(h1);
            chain = chain.AddUnique(h1);
            chain = chain.AddUnique(h2);
            chain = chain.AddUnique(h1);

            Assert.Equal(2, chain.GetHandlerCount());

            chain!.Invoke();
            Assert.Equal(11, receiver.CallCount);
        }

        [Fact]
        public void RemoveAll_RemovesAllOccurrencesOfHandler()
        {
            Action h1 = () => { };
            Action h2 = () => { };

            Action? chain = null;
            chain += h1;
            chain += h2;
            chain += h1;

            Assert.Equal(3, chain.GetHandlerCount());

            chain = chain.RemoveAll(h1);
            Assert.Equal(1, chain.GetHandlerCount());
            Assert.True(chain.HasHandler(h2));
            Assert.False(chain.HasHandler(h1));

            chain = chain.RemoveAll(h2);
            Assert.Null(chain);
        }
        #endregion

        #region SafeInvoke Tests
        [Fact]
        public void SafeInvoke_NullDelegate_DoesNotThrow()
        {
            Action? empty = null;
            empty.SafeInvoke();

            Action<int>? emptyInt = null;
            emptyInt.SafeInvoke(42);

            Action<int, string>? emptyTwo = null;
            emptyTwo.SafeInvoke(1, "test");
        }

        [Fact]
        public void SafeInvoke_IsolatesExceptionsAndContinuesExecution()
        {
            var called = new List<string>();
            var exceptions = new List<Exception>();

            Action? chain = null;
            chain += () => called.Add("first");
            chain += () => throw new InvalidOperationException("boom");
            chain += () => called.Add("third");

            chain.SafeInvoke(ex => exceptions.Add(ex));

            Assert.Equal(new[] { "first", "third" }, called);
            Assert.Single(exceptions);
            Assert.IsType<InvalidOperationException>(exceptions[0]);
        }

        [Fact]
        public void SafeInvoke_GenericOverloads_PassArgumentsAndIsolateExceptions()
        {
            var sum = 0;
            var errorCount = 0;

            Action<int>? act1 = null;
            act1 += x => sum += x;
            act1 += _ => throw new Exception("err1");
            act1 += x => sum += x * 2;

            act1.SafeInvoke(5, _ => errorCount++);
            Assert.Equal(15, sum);
            Assert.Equal(1, errorCount);

            var log = string.Empty;
            Action<string, int>? act2 = null;
            act2 += (s, n) => log = $"{s}:{n}";
            act2 += (_, _) => throw new Exception("err2");

            act2.SafeInvoke("item", 7, _ => errorCount++);
            Assert.Equal("item:7", log);
            Assert.Equal(2, errorCount);
        }
        #endregion
    }
}
