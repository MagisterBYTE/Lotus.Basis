using System;
using System.IO;
using System.Text;
using System.Xml;
using Lotus.Core;
using Xunit;

namespace Lotus.Core.Extensions
{
    public class XmlExtensionTests
    {
        private enum SampleMode
        {
            None = 0,
            Fast = 1,
            Accurate = 2
        }

        #region XmlWriter / XmlReader RoundTrip Tests
        [Fact]
        public void ScalarAttributes_WriteAndReadRoundTrip_PreserveValuesAndInvariantCulture()
        {
            var expectedDate = new DateTime(2026, 12, 28, 14, 30, 0, DateTimeKind.Utc);

            using var sw = new StringWriter();
            using (var writer = XmlWriter.Create(sw))
            {
                writer.WriteStartElement("Settings");
                writer.WriteStringToAttribute("str", "Hello");
                writer.WriteBooleanToAttribute("flag", true);
                writer.WriteIntegerToAttribute("intVal", -42);
                writer.WriteLongToAttribute("longVal", 9_000_000_000L);
                writer.WriteSingleToAttribute("floatVal", 3.14f);
                writer.WriteDoubleToAttribute("doubleVal", 2.718281828);
                writer.WriteEnumToAttribute("mode", SampleMode.Accurate);
                writer.WriteDateTimeAttribute("createdAt", expectedDate);
                writer.WriteEndElement();
            }

            using var sr = new StringReader(sw.ToString());
            using var reader = XmlReader.Create(sr);

            Assert.True(reader.MoveToElement("Settings"));
            Assert.Equal("Hello", reader.ReadStringFromAttribute("str"));
            Assert.True(reader.ReadBooleanFromAttribute("flag"));
            Assert.Equal(-42, reader.ReadIntegerFromAttribute("intVal"));
            Assert.Equal(9_000_000_000L, reader.ReadLongFromAttribute("longVal"));
            Assert.Equal(3.14f, reader.ReadSingleFromAttribute("floatVal"), 4);
            Assert.Equal(2.718281828, reader.ReadDoubleFromAttribute("doubleVal"), 6);
            Assert.Equal(SampleMode.Accurate, reader.ReadEnumFromAttribute<SampleMode>("mode"));
            Assert.Equal(expectedDate, reader.ReadDateTimeFromAttribute("createdAt"));
        }

        [Fact]
        public void ListAttributes_WriteAndReadRoundTrip_SeparateValuesWithCommasAndTrimNewlines()
        {
            var ints = new[] { 1, 2, 3, 4, 5 };
            var floats = new[] { 1.5f, -2.25f, 3.75f };
            var doubles = new[] { 10.1, 20.2, 30.3 };

            using var sw = new StringWriter();
            using (var writer = XmlWriter.Create(sw))
            {
                writer.WriteStartElement("Data");
                writer.WriteIntegerListToAttribute("ints", ints, itemsPerLine: 2);
                writer.WriteSingleListToAttribute("floats", floats, itemsPerLine: 2);
                writer.WriteDoubleListToAttribute("doubles", doubles, itemsPerLine: 2);
                writer.WriteEndElement();
            }

            using var sr = new StringReader(sw.ToString());
            using var reader = XmlReader.Create(sr);

            Assert.True(reader.MoveToElement("Data"));
            Assert.Equal(ints, reader.ReadIntegersFromAttribute("ints"));
            Assert.Equal(floats, reader.ReadSinglesFromAttribute("floats"));
            Assert.Equal(doubles, reader.ReadDoublesFromAttribute("doubles"));
        }

        [Fact]
        public void MissingOrInvalidAttributes_ReturnDefaultsWithoutThrowing()
        {
            using var sr = new StringReader("<EmptyElement badFloat=\"abc\" badEnum=\"Unknown\" badUri=\"http://[invalid\" />");
            using var reader = XmlReader.Create(sr);

            Assert.True(reader.MoveToElement("EmptyElement"));
            Assert.Equal(7.5f, reader.ReadSingleFromAttribute("badFloat", 7.5f));
            Assert.Equal(9.25d, reader.ReadDoubleFromAttribute("missingDouble", 9.25d));
            Assert.Equal(SampleMode.Fast, reader.ReadEnumFromAttribute("badEnum", SampleMode.Fast));
            Assert.Null(reader.ReadVersionFromAttribute("missingVersion"));
            Assert.Null(reader.ReadUriFromAttribute("missingUri"));
            Assert.Null(reader.ReadUriFromAttribute("badUri"));
        }

        [Fact]
        public void MoveToNextElement_NavigatesSequentiallyAndStopsAtEof()
        {
            using var sr = new StringReader("<!-- comment --><Root><Child /></Root>");
            using var reader = XmlReader.Create(sr);

            Assert.True(reader.MoveToNextElement());
            Assert.Equal("Root", reader.Name);

            reader.Read();
            Assert.True(reader.MoveToNextElement());
            Assert.Equal("Child", reader.Name);

            reader.Read();
            Assert.False(reader.MoveToNextElement());
        }
        #endregion

        #region XmlDocument / XmlNode Tests
        [Fact]
        public void XmlNode_AttributeGetters_SupportCaseInsensitiveLookupAndDependentAttributes()
        {
            var xml = "<Config FLAG=\"true\" Count=\"15\" Big=\"5000000000\" Ratio=\"1.5\" Precise=\"3.1415926535\" Price=\"99.95\" Mode=\"fast\" Date=\"2026-12-28T10:00:00Z\">" +
                      "<Param name=\"ServerUrl\" value=\"https://lotus.local\" />" +
                      "<Param name=\"BrokenParam\" />" +
                      "</Config>";

            var doc = new XmlDocument();
            doc.LoadXml(xml);

            var root = doc.DocumentElement!;
            Assert.True(root.GetAttributeValueFromNameAsBoolean("flag"));
            Assert.Equal(15, root.GetAttributeValueFromNameAsInteger("count"));
            Assert.Equal(5_000_000_000L, root.GetAttributeValueFromNameAsLong("big"));
            Assert.Equal(1.5f, root.GetAttributeValueFromNameAsSingle("ratio"), 4);
            Assert.Equal(3.1415926535, root.GetAttributeValueFromNameAsDouble("precise"), 8);
            Assert.Equal(99.95m, root.GetAttributeValueFromNameAsDecimal("price"));
            Assert.Equal(SampleMode.Fast, root.GetAttributeValueFromNameAsEnum<SampleMode>("mode"));
            Assert.Equal(new DateTime(2026, 12, 28, 10, 0, 0, DateTimeKind.Utc), root.GetAttributeValueFromNameAsDateTime("date"));

            var param1 = root.ChildNodes[0]!;
            Assert.Equal("https://lotus.local", param1.GetAttributeValueFromDependentName("ServerUrl", "fallback"));

            var param2 = root.ChildNodes[1]!;
            Assert.Equal("fallback", param2.GetAttributeValueFromDependentName("BrokenParam", "fallback"));
        }
        #endregion
    }
}
