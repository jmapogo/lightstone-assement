using System;
using System.Text;
using LightstoneConsole;

namespace WordReverseTests
{
    [TestFixture]
    public class WordReverseManagerTests
    {
        const int SENTENCE_MAX_LENGTH_LIMIT = 25;

        [Test]
        public void FormatUserInput_3ValidInput_OutputTheFormatedSentences()
        {
            ISentenceValidator sentenceValidator = new SentenceValidator(SENTENCE_MAX_LENGTH_LIMIT);
            IWordReverser wordReverser = new WordReverser(sentenceValidator); 

            string[] userInput = new string[] {
                "this is a test",
                "foobar",
                "all your base"
            };

            StringBuilder expectedOutput = new StringBuilder();
            expectedOutput.AppendLine("Case 1: test a is this");
            expectedOutput.AppendLine("Case 2: foobar");
            expectedOutput.AppendLine("Case 3: base your all");

            IWordReverseManager wordReverseManager = new WordReverseManager
            (
                reverser: wordReverser,
                userInput: userInput 
            );

            //Act
            StringBuilder result = wordReverseManager.FormatUserInput();

            //Assert
            Assert.That(result.ToString(), Is.EqualTo(expectedOutput.ToString())); 

        }
    }
}