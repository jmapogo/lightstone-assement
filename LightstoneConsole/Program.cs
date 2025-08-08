 
using System.Text;
using LightstoneConsole;

const int SENTENCE_MAX_LENGTH_LIMIT = 5;
ISentenceValidator sentenceValidator = new SentenceValidator(SENTENCE_MAX_LENGTH_LIMIT);
IWordReverser reverser = new WordReverser(sentenceValidator);

while (true)
{
    bool InputIsValid = true;

    Console.Write("How many test cases would you like to reverse? (^C to exit): ");
    int inputCount = 0;

    if (!int.TryParse(Console.ReadLine(), out inputCount))
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Invalid test case count");
        continue;
    }

    string[] UserInput = new string[inputCount];

    for (int i = 0; i < inputCount; i++)
    {
        Console.Write($"Please input sentence [{i + 1}]: ");

        string tmpInput = Console.ReadLine();
        try
        {
#pragma warning disable CS8604 // Possible null reference argument.
            if (sentenceValidator.isValid(tmpInput))
            {
                UserInput[i] = tmpInput;
            }
            else
            {
                break; // will never be hit
            }
#pragma warning restore CS8604 // Possible null reference argument.

        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(ex.Message);
            InputIsValid = false;
            break;
        }
    }
    if (InputIsValid)
    {
        IWordReverseManager wordReverseManager = new WordReverseManager(reverser, UserInput);

        StringBuilder formattedOutput = wordReverseManager.FormatUserInput();

        Console.WriteLine();
        Console.WriteLine("Your reversed sentence(s): ");
        Console.WriteLine(formattedOutput.ToString());
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.White;
    }
}

 