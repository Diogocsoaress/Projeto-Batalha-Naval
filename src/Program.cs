using System;

namespace BatalhaNaval
{
    class Program
    {
        static void Main(string[] args)
        {
            Help.Print();
            CommandHandler handler = new CommandHandler();

            while (true)
            {
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    break;

                string response = handler.Process(input);
                Console.WriteLine(response);
            }
        }
    }
}
