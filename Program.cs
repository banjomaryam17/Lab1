namespace Lab_1;

class Program
{
    static void Main(string[] args)
    {
        evenOrOdd(678821);
        sumOfNum();
        isPrime();
        isPlural();
        factorial();
        Ques10();
        Ques9();
    }

    static void evenOrOdd(int number)
    {
        
        if (number % 2 == 0)
        {
           Console.WriteLine("Number "+ number + " is Even");
        }
        else
        {
            Console.WriteLine("Number "+number + " is Odd");
        }
    }

    static void sumOfNum()
    {
        Console.WriteLine("Enter a number:");
        int num = Convert.ToInt32(Console.ReadLine());
        int sum = 0;
        for (int i = 0; i <= num; i++)
        {
            sum += i;
        }
        Console.WriteLine("The sum of numbers from 1 to " + num + " is: "  + sum);
    }

    static void isPrime()
    {
        Console.WriteLine("Enter a number:");
        int num = Convert.ToInt32(Console.ReadLine());
        if (num % num == 0 && num % 1 == num)
        {
            Console.WriteLine("The number " + num + " is a prime number");
        }
        else
        {
            Console.WriteLine("The number " + num + " is not a prime number");
        }
    }

    static void isPlural()
    {
        Console.WriteLine("Enter a string:");
        if (Console.ReadLine().Contains("s"))
        {
            Console.WriteLine("The word "+ Console.ReadLine() + " is plural");
        }
    }

    static void factorial()
    {
        int num = 10;
        int fact = 1;
        for (int i = 1; i<=num; i++)
        {
            fact *= i;
        }
        Console.WriteLine("The factorial of " + num + " is " + fact);
        
    }

    static void Ques9()
    {
        int sum = 0;
        int sum2 = 1;
        for (int i = 1; i <= 10; i++)
        {
            if (i % 2 == 0)
            {
                sum += i;
            }
            else
            {
                sum2*= i;
            }
        }
        Console.WriteLine("The sum of even numbers =" + sum);
        Console.WriteLine("The product of odd numbers =" + sum2);
    }

    static void Ques10()
    {
        Console.WriteLine("Enter a start number:");
        int num = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter a end number:");
        int num2 = Convert.ToInt32(Console.ReadLine());
        int sum = 0;
        int count = 0;
        for (int i = num; i <= num2 ;i++)
        {
            sum += i;
            count++;
        }
        double average = (sum)/count;
        Console.WriteLine("The average of the numbers from start number to end number = " + average);
    }
}