using System.Collections.Generic;
using Xunit;

namespace WordReverser.Tests
{
    public class SimpleWordReverserTests
    {
        [Theory]
        [InlineData("this is a test", "test a is this")]
        [InlineData("foobar", "foobar")]
        [InlineData("all your base", "base your all")]
        [InlineData("", "")]
        [InlineData("single", "single")]
        public void ReverseWords_ShouldCorrectlyReverseInput(string input, string expected)
        {
            var reverser = new SimpleWordReverser();
            var result = reverser.ReverseWords(input);
            Assert.Equal(expected, result);
        }
    }

    public class MockInputReader : IInputReader
    {
        private readonly IEnumerable<string> _lines;

        public MockInputReader(IEnumerable<string> lines)
        {
            _lines = lines;
        }

        public IEnumerable<string> ReadInputLines()
        {
            return _lines;
        }
    }

    public class MockOutputWriter : IOutputWriter
    {
        public List<string> OutputLines { get; } = new List<string>();

        public void WriteOutput(IEnumerable<string> results)
        {
            OutputLines.AddRange(results);
        }
    }

    public class WordReversalProcessorTests
    {
        [Fact]
        public void Process_ShouldHandleMultipleCasesCorrectly()
        {
            // Arrange
            var inputLines = new List<string> { "this is a test", "foobar", "all your base" };
            var mockReader = new MockInputReader(inputLines);
            var mockWriter = new MockOutputWriter();
            var processor = new WordReversalProcessor(
                mockReader,
                new SimpleWordReverser(),
                mockWriter);

            // Act
            processor.Process();

            // Assert
            Assert.Equal(3, mockWriter.OutputLines.Count);
            Assert.Equal("Case 1: test a is this", mockWriter.OutputLines[0]);
            Assert.Equal("Case 2: foobar", mockWriter.OutputLines[1]);
            Assert.Equal("Case 3: base your all", mockWriter.OutputLines[2]);
        }

        [Fact]
        public void Process_ShouldHandleEmptyInput()
        {
            // Arrange
            var inputLines = new List<string>();
            var mockReader = new MockInputReader(inputLines);
            var mockWriter = new MockOutputWriter();
            var processor = new WordReversalProcessor(
                mockReader,
                new SimpleWordReverser(),
                mockWriter);

            // Act
            processor.Process();

            // Assert
            Assert.Empty(mockWriter.OutputLines);
        }
    }
}