using System;

namespace LightstoneConsole
{
     
    public class WordReverser : IWordReverser
    {
        private readonly ISentenceValidator _sentenceValidator;

        public WordReverser(ISentenceValidator sentenceValidator) {
            _sentenceValidator = sentenceValidator;
        }
        public string ReverseSentence(string Sentence)
        {
            try
            {
                if (!_sentenceValidator.isValid(Sentence))
                    throw new ArgumentException("Invalid User Input");

                var words = Sentence.Split(' ');

                Array.Reverse(words); // array ref reversed, nothing returned

                string ReversedWord = string.Join(" ", words);

                return ReversedWord;
            }
            catch (Exception)
            {
                throw;
            }
        }

      
    }
}