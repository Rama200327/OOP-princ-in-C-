using System;
using System.IO;

class Program
{
    static void Main()
    {
        string filePath = "data.txt";

        try
        {
            File.WriteAllText(filePath,
                "Name: Ahmed\n" +
                "Specialization: Computer Science\n" +
                "Age: 22\n" +
                "Description: I am a student learning C# and OOP concepts."
            );

            Console.WriteLine("📄 File Content:\n");

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }

            string text = File.ReadAllText(filePath);

            int charCount = 0;

            foreach (char c in text)
            {
                if (!char.IsWhiteSpace(c))
                    charCount++;
            }

            string[] words = text.Split(new char[] { ' ', '\n', '\r', '\t', ':' },
                                        StringSplitOptions.RemoveEmptyEntries);

            int wordCount = words.Length;

            Console.WriteLine("\n Statistics:");
            Console.WriteLine("Characters (no spaces): " + charCount);
            Console.WriteLine("Words: " + wordCount);
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Error occurred: " + ex.Message);
        }
    }
}