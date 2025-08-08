using LightstoneConsole;

namespace LightstoneTests
{

       [TestFixture]
 public class WordReverserTests
    {
        ISentenceValidator sentenceValidator;
        IWordReverser _reverser;
        const int SENTENCE_MAX_LENGTH_LIMIT = 25;
        [SetUp]
        public void Setup()
        {
            sentenceValidator = new SentenceValidator(SENTENCE_MAX_LENGTH_LIMIT);
            _reverser = new WordReverser(sentenceValidator);
        }

        [Test]
        [TestCase(null)] // null
        [TestCase("")] // zero
        [TestCase("word word word word word word word word word word word word word word word word word word word word word word word word word word word")] //over 25
        public void ReverseSentence_LengthCheck_FailsIfExceeds25SpacesAndCharactersCombined(string? words)
        { 
            Assert.Throws<ArgumentException>(() => _reverser.ReverseSentence(words));
        }

        [Test]
        public void ReverseSentence_SentenceCheck_FailsIfSentenceContainsSpecialCharsOtherThanASpace()
        { 
            string words = "word !";
            //var result = _reverser.ReverseSentence(words);

            Assert.Throws<ArgumentException>(() => _reverser.ReverseSentence(words));
        }

        [Test]
        public void ReverseSentence_SentenceCheck_FailsIfStartsWithASpace()
        { 
            string words = " this is a test";
            //var result = _reverser.ReverseSentence(words);

            Assert.Throws<ArgumentException>(() => _reverser.ReverseSentence(words));
        }

        [Test]
        public void ReverseSentence_SentenceCheck_FailsIfThereisOneOrMoreSpacesInARow()
        { 
            string words = "word  ";

            Assert.Throws<ArgumentException>(() => _reverser.ReverseSentence(words));

        }
    }
}