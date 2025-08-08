using System;
using System.Collections.Generic;
using System.Linq;

namespace WordReverser
{
    public interface IInputReader
    {
        IEnumerable<string> ReadInputLines();
    }

    public class ConsoleInputReader : IInputReader
    {
        public IEnumerable<string> ReadInputLines()
        {
            int caseCount = int.Parse(Console.ReadLine());
            for (int i = 0; i < caseCount; i++)
            {
                yield return Console.ReadLine();
            }
        }
    }

    public interface IWordReverser
    {
        string ReverseWords(string input);
    }

    public class SimpleWordReverser : IWordReverser
    {
        public string ReverseWords(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            var words = input.Split(' ');
            Array.Reverse(words);
            return string.Join(" ", words);
        }
    }

    public interface IOutputWriter
    {
        void WriteOutput(IEnumerable<string> results);
    }

    public class ConsoleOutputWriter : IOutputWriter
    {
        public void WriteOutput(IEnumerable<string> results)
        {
            foreach (var result in results)
            {
                Console.WriteLine(result);
            }
        }
    }

    public class WordReversalProcessor
    {
        private readonly IInputReader _inputReader;
        private readonly IWordReverser _wordReverser;
        private readonly IOutputWriter _outputWriter;

        public WordReversalProcessor(
            IInputReader inputReader,
            IWordReverser wordReverser,
            IOutputWriter outputWriter)
        {
            _inputReader = inputReader ?? throw new ArgumentNullException(nameof(inputReader));
            _wordReverser = wordReverser ?? throw new ArgumentNullException(nameof(wordReverser));
            _outputWriter = outputWriter ?? throw new ArgumentNullException(nameof(outputWriter));
        }

        public void Process()
        {
            var inputLines = _inputReader.ReadInputLines();
            var results = ProcessLines(inputLines);
            _outputWriter.WriteOutput(results);
        }

        private IEnumerable<string> ProcessLines(IEnumerable<string> inputLines)
        {
            int caseNumber = 1;
            foreach (var line in inputLines)
            {
                var reversed = _wordReverser.ReverseWords(line);
                yield return $"Case {caseNumber++}: {reversed}";
            }
        }
    }

    public static class Program
    {
        public static void Main()
        {
            var processor = new WordReversalProcessor(
                new ConsoleInputReader(),
                new SimpleWordReverser(),
                new ConsoleOutputWriter());

            processor.Process();
        }
    }
}