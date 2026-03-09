namespace Strings_Ortiz_Victor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Input a character plz:");                                                //
            char myChar = Console.ReadKey().KeyChar;                                                    //
            bool isLetter = Char.IsLetter(myChar);                                                      //
            string space = "\n";                                                                        //
            Console.WriteLine(space);                                                                   //
            Console.WriteLine(myChar + " is a letter:" + isLetter);                                     //
            Console.WriteLine(space);                                                                   // 
            Console.WriteLine("Plz input a string of words: ");                                         // Aks the user to type out some words
            string lottaWords = Console.ReadLine();                                                     // Saves the response to a variable called lottaWords
            Console.WriteLine("Plz input a word to look for: ");                                        // Asks the user a question
            string oneWord = Console.ReadLine();                                                        // Saves the response to a variable called oneWord
            bool probably = lottaWords.Contains(oneWord);                                               // Checks if oneWord is in the sentance
            Console.WriteLine($"{oneWord} exists in {lottaWords}: that is probably... {probably}!");    // Prints if oneWord is in the sentance

        }
    }
}
