using System.Text;

namespace LightstoneConsole
{
    public class WordReverseManager : IWordReverseManager
    {
        private readonly IWordReverser _reverser;
        private readonly string[] _userInput;
        public WordReverseManager(IWordReverser reverser, string[] userInput)
        {
            _reverser = reverser;
            _userInput = userInput;
        }
        /// <summary>
        /// 
        /// </summary> 
        /// <returns> 
        ///     Case 1: ReversedUserInput[i]
        ///     Case 2: ReversedUserInput[i]
        ///     Case 3: ReversedUserInput[i]
        /// </returns>
        /// <exception cref="NotImplementedException"></exception>
        public StringBuilder FormatUserInput()
        {
            if (_reverser is null || _userInput is null || _userInput.Length == 0)
                throw new ArgumentException("Invalid User Input");

            StringBuilder formattedOuput = new StringBuilder();
            int caseCounter = 0;

            foreach (var sentence in _userInput)
            {
                string reversedSentence = _reverser.ReverseSentence(sentence);

                string formattedLine = $"Case {++caseCounter}: {reversedSentence}";

                formattedOuput.AppendLine(formattedLine);
            }

            return formattedOuput;
        }
    }
}