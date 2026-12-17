using System;

class Datatype
{
    static void Main()
    {
        string name = "Aabubakar";
        int age = 13;
        double height = 5.9;
        char grade = 'A';
        bool isStudent = true;

        Console.WriteLine("Student's Information:");
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Height: " + height);
        Console.WriteLine("Grade: " + grade);
        Console.WriteLine("Is Student: " + isStudent);

        Console.Write("Enter the length of the square:");
        int length = int.Parse(Console.ReadLine());
        int area = length * length;
        Console.WriteLine("Area of square is " + area);


        Console.Write("Enter you marks : ");
        int marks = int.Parse(Console.ReadLine());
        if(marks>=50)
        {
            Console.WriteLine("You are passed");
        }
        else
        {
            Console.WriteLine("You are failed");
        }

        for(int i=1; i<=5; i++)
        {
            Console.Write("Welcome to C# ");
        }

        int num;
        int sum = 0;
        Console.Write("Enter a number: ");
        num = int.Parse(Console.ReadLine());
        while(num!=-1)
        {
            sum +=num;
            Console.Write("Enter a number: ");
            num = int.Parse(Console.ReadLine());
        }
        Console.WriteLine("Sum of numbers is: " + sum);

        //  write a program that takes 3 numbers from user and print the largest number
        Console.Write("Enter first number: ");
        int num1 = int.Parse(Console.ReadLine());
        Console.Write("Enter second number: ");
        int num2 = int.Parse(Console.ReadLine());
        Console.Write("Enter third number: ");
        int num3 = int.Parse(Console.ReadLine());
        if(num1>=num2 && num1>=num3)
        {
            Console.WriteLine("Largest number is: " + num1);
        }
        else if(num2>=num1 && num2>=num3)
        {
            Console.WriteLine("Largest number is: " + num2);
        }
        else
        {
            Console.WriteLine("Largest number is: " + num3);
        }
    }


}