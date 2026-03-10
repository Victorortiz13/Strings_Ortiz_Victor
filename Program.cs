namespace Strings_Ortiz_Victor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Input a character plz:");                                                // Asks user to input a character
            char myChar = Console.ReadKey().KeyChar;                                                    // Assaigns input to a variable
            bool isLetter = Char.IsLetter(myChar);                                                      // Checks if the character user entered is a letter
            string space = "\n";                                                                        // Makes a line of space
            Console.WriteLine(space);                                                                   // Adds a line of space from the variable space
            Console.WriteLine(myChar + " is a letter:" + isLetter);                                     // Prints the results to the console
            Console.WriteLine(space);                                                                   // Adds a line of space from the variable space
            Console.WriteLine("Plz input a string of words: ");                                         // Asks the user to type out some words
            string lottaWords = Console.ReadLine();                                                     // Saves the response to a variable called lottaWords
            Console.WriteLine("Plz input a word to look for: ");                                        // Asks the user a question
            string oneWord = Console.ReadLine();                                                        // Saves the response to a variable called oneWord
            bool probably = lottaWords.Contains(oneWord);                                               // Checks if oneWord is in the sentance
            Console.WriteLine($"{oneWord} exists in {lottaWords}: that is probably... {probably}!");    // Prints if oneWord is in the sentance

        }
    }
}
