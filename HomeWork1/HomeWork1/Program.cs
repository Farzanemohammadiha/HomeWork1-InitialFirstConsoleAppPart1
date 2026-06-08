using System;

class Program
{
    static void Main()
    {
        // تمرین اول
        int age = 20;
        const string wellcomeMessage = "Welcome to C#";
        Console.WriteLine(age);
        Console.WriteLine(wellcomeMessage);

        Console.WriteLine("**********************************************");


        // تمرین دوم
        Console.WriteLine("Please enter your name and age");
        string name = Console.ReadLine();
        int age1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"Hello, {name}. You are {age1} years old.");

        Console.WriteLine("**********************************************");


        // تمرین سوم
        int guessNum = 7;
        bool isCorrect = false;

        Console.WriteLine("Please guess a number between 1 to 10");

        for (int i = 0; i < 5; i++)
        {
            int choice = Convert.ToInt32(Console.ReadLine());

            while (choice != guessNum)
            {
                if (choice < guessNum)
                {
                    Console.WriteLine("smaller than the right number");
                }
                else
                {
                    Console.WriteLine("bigger than the right number");
                }

                break; 
            }

            if (choice == guessNum)
            {
                Console.WriteLine("Congratulations");
                isCorrect = true;
                break; 
            }

            if (!isCorrect && i < 4)
            {
                Console.WriteLine("Try again:");
            }
        }

        if (!isCorrect)
        {
            Console.WriteLine("The right number is " + guessNum);
        }



        Console.WriteLine("********************************************");




        // تمرین چهارم
        string secretWord = "C#";
        int counter = 0;

        while (counter < 5)
        {
            Console.WriteLine("please guess the word: ");
            string word = Console.ReadLine();

            if (word == secretWord)
            {
                Console.WriteLine("congratulations your guess is right");
                break;
            }

            Console.WriteLine("Wrong!");
            counter++;
        }

        // تمرین پنجم
        int n;

        while (true)
        {
            Console.Write("Enter a positive number (>= 1): ");
            n = Convert.ToInt32(Console.ReadLine());

            if (n >= 1)
                break;

            Console.WriteLine("Invalid Number should be >= 1");
        }

        int sum = 0;

        for (int i = 1; i <= n; i++)
        {
            if (i % 2 != 0)
            {
                sum += i;
            }
        }

        Console.WriteLine("Sum of numbers: " + sum);
    }
}