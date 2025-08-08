using System;

namespace LightstoneConsole
{

    public class SentenceValidator : ISentenceValidator
    {
        private readonly int _maxLimit = 0;
        public SentenceValidator(int maxLimit)
        {
            _maxLimit = maxLimit;
        }
        private SentenceValidator() { }
        public bool isValid(string Sentence)
        {
            if (
                Sentence is null
                || Sentence.Length == 0
                || Sentence.Length > _maxLimit
                )
                throw new ArgumentException($"Invalid Sentence length must be between 1 and {_maxLimit} inclusively");

            if (HasSpecialChars(Sentence))
                throw new ArgumentException("Sentence must not contain any spacial characters other than a space");


            if (Sentence.StartsWith(' '))
                throw new ArgumentException("Sentence must not start with a space");

            if (Sentence.IndexOf("  ") > -1) //Double Space or more. first instance
                throw new ArgumentException("There must be exactly one space character between each pair of consecutive words");


            return true;
        }

        private bool HasSpecialChars(string Sentence)
        {
            //a-z (97 - 122)
            int a = 97, z = 122;
            //A-Z (65 - 90)
            int A = 65, Z = 90;
            //space (32)
            int space = 32;

            var SentenceCharArray = Sentence.ToCharArray();

            bool IContainsSpecials = false;
            foreach (char character in SentenceCharArray)
            {
                int CharASCIICode = (int)character;

                if (CharASCIICode >= a && CharASCIICode <= z) //check in a-z
                    continue;
                else if (CharASCIICode >= A && CharASCIICode <= Z) //check in A-Z
                    continue;
                if (CharASCIICode == space) //check space
                    continue;
                else // Must contain something else other than [a-zA-Z( )]
                {
                    IContainsSpecials = true;
                    break; // no need to check further
                }
            }
            return IContainsSpecials;
        }
    }
}