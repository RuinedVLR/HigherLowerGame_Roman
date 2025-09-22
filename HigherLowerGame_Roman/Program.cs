using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HigherLowerGame_Roman
{
    internal class Program
    {
        static Random random = new Random();
        
        
        static void Main(string[] args)
        {
            //"Higher, Lower" Game

            int randomNum = random.Next(0, 100);

            Console.WriteLine("Guess number from 0 to 100: ");
            string userInput = Console.ReadLine();
            int userNum = int.Parse(userInput);

            while (true)
            {
                if (userNum < 0)
                {
                    Console.WriteLine("Your number is out of range, try again: ");
                    userInput = Console.ReadLine();
                    userNum = int.Parse(userInput);
                }
                else if (userNum > 100)
                {
                    Console.WriteLine("Your number is out of range, try again: ");
                    userInput = Console.ReadLine();
                    userNum = int.Parse(userInput);
                }
                else if (userNum < randomNum)
                {
                    Console.WriteLine("Higher, try again: ");
                    userInput = Console.ReadLine();
                    userNum = int.Parse(userInput);
                }
                else if (userNum > randomNum)
                {
                    Console.WriteLine("Lower, try again: ");
                    userInput = Console.ReadLine();
                    userNum = int.Parse(userInput);
                }
                else
                {
                    Console.WriteLine("You guessed the number, you win!");
                    break;
                }
            }
        }
    }
}
