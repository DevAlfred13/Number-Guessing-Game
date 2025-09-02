using System;

namespace NumberGuessingGame
{

    class ProgramA
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Number Guessing Game!");
            Console.WriteLine("I'm thinking of a number between 1 and 10.");
            Random random = new Random();
            int numberToGuess = random.Next(1, 11);

                 while (true)
                 {
                        try
                        {                                                                                                                                                                                                                                                 
                                Console.Write("Enter your guess: ");
                                int userGuess = int.Parse(Console.ReadLine());
                                
                                    if (userGuess < 1 || userGuess > 10)
                                    {
                                        Console.WriteLine("Please enter a number between 1 and 10.");
                                        continue;
                                    }
                                    else if (userGuess < numberToGuess)
                                    {
                                        Console.WriteLine("Too low!");
                                    }
                                    else if (userGuess > numberToGuess)
                                    {
                                        Console.WriteLine("Too high!");
                                    }

                                    if (userGuess != numberToGuess)
                                    {
                                        Console.WriteLine("Try Again!");
                                    }

                                    else
                                    {
                                        Console.WriteLine("Thats correct! Thank you for playing!");
                                        break;
                                    }

                        }

                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid input. Please enter a number between 1 and 10.");
                            continue;
                        }
                        catch (OverflowException)
                        {
                            Console.WriteLine("Please enter a number between 1 and 10.");
                            continue;

                    
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                            continue;
                        }




                 }



                
        }
    
    }


}