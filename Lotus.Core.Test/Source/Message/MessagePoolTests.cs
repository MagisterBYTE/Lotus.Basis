using System;

namespace Lotus.Core.Message
{
    /// <summary>
    /// Проверяет работу издателя сообщений с пулом объектов.
    /// </summary>
    public class MessagePoolTests
    {
        private sealed class Handler : ILotusMessageHandler
        {
            private readonly Action<MessageArgs> _onMessage;

            public Handler(Action<MessageArgs> onMessage)
            {
                _onMessage = onMessage;
            }

            public int OnMessageHandler(MessageArgs args)
            {
                _onMessage(args);
                return XMessageHandlerResultCode.PROCESSED;
            }
        }

        [Fact]
        public void OnUpdate_WithoutHandlers_ReturnsMessageToPool()
        {
            var publisher = new Publisher();

            publisher.SendMessage("Test");
            Assert.Equal(1, publisher.MessageArgsPools.ActiveCount);

            publisher.OnUpdate();
            Assert.Equal(0, publisher.MessageArgsPools.ActiveCount);
        }

        [Fact]
        public void OnUpdate_TypedMessage_ReturnsMessageToTypedPool()
        {
            var publisher = new Publisher();
            MessageArgs? received = null;
            publisher.RegisterMessageHandler(new Handler(args =>
            {
                received = args;
                Assert.True(args.IsPoolObject);
                Assert.Equal(42, Assert.IsType<MessageArgs<int>>(args).TypedData);
            }));

            publisher.SendMessage<int>("Test", 42);
            var typedPool = publisher._typedPools[typeof(int)];
            Assert.Equal(1, typedPool.ActiveCount);

            publisher.OnUpdate();

            Assert.NotNull(received);
            Assert.False(received.IsPoolObject);
            Assert.Equal(0, typedPool.ActiveCount);
        }

        [Fact]
        public void OnUpdate_HandlerThrows_ReturnsMessageToPool()
        {
            var publisher = new Publisher();
            publisher.RegisterMessageHandler(new Handler(_ => throw new InvalidOperationException()));
            publisher.SendMessage("Test", new object());

            Assert.Throws<InvalidOperationException>(publisher.OnUpdate);
            Assert.Equal(0, publisher.MessageArgsPools.ActiveCount);
        }

        [Fact]
        public void SendMessage_ExternallyTakenPooledMessage_IsReturnedToPool()
        {
            var publisher = new Publisher();
            var message = publisher.MessageArgsPools.Take();
            message.Name = "Test";

            Assert.True(message.IsPoolObject);
            publisher.SendMessage(message);
            publisher.OnUpdate();

            Assert.False(message.IsPoolObject);
            Assert.Equal(0, publisher.MessageArgsPools.ActiveCount);
            Assert.Throws<InvalidOperationException>(() => publisher.SendMessage(message));
        }

        [Fact]
        public void SendMessage_PooledMessageDuringDispatch_Throws()
        {
            var publisher = new Publisher();
            publisher.RegisterMessageHandler(new Handler(args =>
            {
                Assert.Throws<InvalidOperationException>(() => publisher.SendMessage(args));
            }));

            publisher.SendMessage("Test");
            publisher.OnUpdate();

            Assert.Empty(publisher.QueueMessages);
            Assert.Equal(0, publisher.MessageArgsPools.ActiveCount);
        }

        [Fact]
        public void OnUpdate_ClearDuringDispatch_ResetsCurrentMessage()
        {
            var publisher = new Publisher();
            MessageArgs? received = null;
            publisher.RegisterMessageHandler(new Handler(args =>
            {
                received = args;
                publisher.Clear();
            }));

            publisher.SendMessage("Test", new object());
            publisher.OnUpdate();

            Assert.NotNull(received);
            Assert.Null(received.Data);
            Assert.False(received.IsPoolObject);
        }

        [Fact]
        public void SendMessage_StandaloneMessage_KeepsItsData()
        {
            var publisher = new Publisher();
            var message = new MessageArgs("Test") { Data = "Value" };

            publisher.SendMessage(message);
            publisher.OnUpdate();

            Assert.Equal("Test", message.Name);
            Assert.Equal("Value", message.Data);
            Assert.False(message.IsPoolObject);
        }
    }
}
