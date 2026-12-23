using System;

namespace Lotus.Core.Message
{
    /// <summary>
    /// Тесты для критических участков Message (исправление отсутствующего присваивания идентификатора).
    /// </summary>
    public class MessageCriticalTests
    {
        /// <summary>
        /// Тест конструктора MessageArgs с именем, идентификатором и источником.
        /// </summary>
        [Fact]
        public void MessageArgs_Constructor_WithNameIdSender_SetsIdCorrectly()
        {
            // Arrange
            var testId = 12345;
            var testName = "TestMessage";
            var testSender = new object();

            // Act
            var messageArgs = new MessageArgs(testName, testId, testSender, false);

            // Assert
            Assert.Equal(testId, messageArgs.Id);
            Assert.Equal(testName, messageArgs.Name);
            Assert.Equal(testSender, messageArgs.Sender);
        }

        /// <summary>
        /// Тест конструкторов MessageArgs: все конструкторы корректно устанавливают Id.
        /// </summary>
        [Fact]
        public void MessageArgs_Constructors_SetIdCorrectly()
        {
            var message1 = new MessageArgs(100, false);
            Assert.Equal(100, message1.Id);

            var message2 = new MessageArgs("Test", 200, false);
            Assert.Equal(200, message2.Id);

            var message3 = new MessageArgs("Test", 300, new object(), false);
            Assert.Equal(300, message3.Id);

            var message4 = new MessageArgs(400, new object(), false);
            Assert.Equal(400, message4.Id);
        }

        /// <summary>
        /// Тест MessageArgs: корректная работа с пулом объектов.
        /// </summary>
        [Fact]
        public void MessageArgs_WithPoolObject_ResetsCorrectly()
        {
            // Arrange
            var message = new MessageArgs("Test", 123, new object(), true);
            Assert.Equal(123, message.Id);
            Assert.Equal("Test", message.Name);
            Assert.NotNull(message.Sender);

            // Act
            message.OnPoolRelease();

            // Assert
            Assert.Equal(0, message.Id);
            Assert.Equal("", message.Name);
            Assert.Null(message.Sender);
        }

        /// <summary>
        /// Тест MessageArgs: корректное преобразование в строку.
        /// </summary>
        [Fact]
        public void MessageArgs_ToString_ReturnsCorrectFormat()
        {
            // Arrange
            var message = new MessageArgs("TestMessage", 123, new object(), false);
            message.Data = "TestData";

            // Act
            var result = message.ToString();

            // Assert
            Assert.Contains("TestMessage", result);
            Assert.Contains("TestData", result);
        }
    }
}
