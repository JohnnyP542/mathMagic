using System;

namespace mathMagic
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            int n1, n2;
            Random rnd = new Random();
            char selection = menu();

            while (selection != 'q')
            {
                n1 = rnd.Next(50) + 1;
                n2 = rnd.Next(50) + 1;

                switch (selection)
                {
                    case 'a':
                        addition(n1, n2);
                        break;
                    case 's':
                        subtraction(n1, n2);
                        break;
                    case 'm':
                        multiplication(n1, n2);
                        break;
                    case 'd':
                        division(n1, n2);
                        break;
                    default:
                        Console.WriteLine("You made an invalid selection, please try again");
                        break;
                }

                selection = menu();
            }
        }

        private static void addition(int n1, int n2)
        {
            int missed = 0;
            int result = n1 + n2;

            while (missed < 10)
            {
                Console.Write($"{n1} + {n2} = ");
                if (int.TryParse(Console.ReadLine(), out int answer))
                {
                    if (answer == result)
                    {
                        rightFeedback();
                        return;
                    }
                }

                wrongFeedback();
                missed++;
            }

            Console.WriteLine("You have missed too many answers, please see tutoring.");
        }

        private static void subtraction(int n1, int n2)
        {
            int missed = 0;
            int result = n1 - n2;

            while (missed < 10)
            {
                Console.Write($"{n1} - {n2} = ");
                if (int.TryParse(Console.ReadLine(), out int answer))
                {
                    if (answer == result)
                    {
                        rightFeedback();
                        return;
                    }
                }

                wrongFeedback();
                missed++;
            }

            Console.WriteLine("You have missed too many answers, please see tutoring.");
        }

        private static void multiplication(int n1, int n2)
        {
            int missed = 0;
            int result = n1 * n2;

            while (missed < 10)
            {
                Console.Write($"{n1} * {n2} = ");
                if (int.TryParse(Console.ReadLine(), out int answer))
                {
                    if (answer == result)
                    {
                        rightFeedback();
                        return;
                    }
                }

                wrongFeedback();
                missed++;
            }

            Console.WriteLine("You have missed too many answers, please see tutoring.");
        }

        private static void division(int n1, int n2)
        {
            try
            {
                int missed = 0;
                int result = n1 / n2;

                while (missed < 10)
                {
                    Console.Write($"{n1} / {n2} = ");
                    int answer = int.Parse(Console.ReadLine());

                    if (answer == result)
                    {
                        rightFeedback();
                        return;
                    }

                    wrongFeedback();
                    missed++;
                }

                Console.WriteLine("You have missed too many answers, please see tutoring.");
            }
            catch (FormatException)
            {
                Console.WriteLine("You have entered bad data.");
            }
            catch (Exception e)
            {
                Console.WriteLine("An error occurred.");
                Console.WriteLine(e.Message);
            }
        }

        private static void wrongFeedback()
        {
            Random r = new Random();
            int num = r.Next(8) + 1;

            switch (num)
            {
                case 1: Console.WriteLine("Incorrect, please try again."); break;
                case 2: Console.WriteLine("Oops, try it again."); break;
                case 3: Console.WriteLine("Nope, better luck next time."); break;
                case 4: Console.WriteLine("No, just no."); break;
                case 5: Console.WriteLine("Wrong."); break;
                case 6: Console.WriteLine("You're bad."); break;
                case 7: Console.WriteLine("Aggggh."); break;
                default: Console.WriteLine("Incorrect."); break;
            }
        }

        private static void rightFeedback()
        {
            Random r = new Random();
            int num = r.Next(8) + 1;

            switch (num)
            {
                case 1: Console.WriteLine("Correct! Nice job."); break;
                case 2: Console.WriteLine("Splendid!"); break;
                case 3: Console.WriteLine("Excellent work!"); break;
                case 4: Console.WriteLine("You got it!"); break;
                case 5: Console.WriteLine("Great answer!"); break;
                case 6: Console.WriteLine("Perfect!"); break;
                case 7: Console.WriteLine("Good job!"); break;
                default: Console.WriteLine("Correct!"); break;
            }
        }

        private static char menu()
        {
            Console.WriteLine("Choose the type of math problem you want to solve");
            Console.WriteLine("a=addition, s=subtraction, m=multiplication, d=division, q=quit");
            int choice = Console.Read();
            Console.ReadLine(); // removes newline from queue
            return Char.ToLower(Convert.ToChar(choice));
        }
    }
}
