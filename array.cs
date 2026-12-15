using System;
class Array
{
    static void Main(String[] args)
    {
        int[] marks = { 50, 60, 70, 80, 90 };
        int sum = 0;
        for(int i=0; i<marks.Length; i++)
        {
            Console.WriteLine(marks[i]);
            sum += marks[i];
        }
        Console.WriteLine("Sum of marks: " + sum);

        int [] numbers = new int[3];
        numbers[0]=65;
        numbers[1]=34;
        numbers[2]=54;
        Console.WriteLine(numbers[1]);

        int[] m = new int[5];
        for(int b=0;b<m.Length;b++)
        {
            Console.WriteLine("Enter number : ");
            m[b] = int.Parse(Console.ReadLine());
        }
        for(int b=0;b<m.Length;b++)
        {
            Console.WriteLine(m[b]);
        }

        int[,] twod = new int[2,2];
        twod[0,0] = 1;
        twod[0,1] =2;
        twod[1,0] = 3;
        twod[1,1] = 4;
        Console.WriteLine(twod[0,0]);

        int[,] d ={{1,2,3},{4,5,6},{7,8,9}};
        // sum of a 2D array using built-in method
        int add = 0;
        for(int i=0;i<d.GetLength(0);i++)
        {
            for(int j=0;j<d.GetLength(1);j++)
            {
                add += d[i,j];
            }
        }

        Console.WriteLine("Sum of 2D array is: " + add);

        // factorial of a number
        int fact = 1;
        Console.WriteLine("Enter a number to find factorial: ");
        int num = int.Parse(Console.ReadLine());
        for(int i=1;i<=num;i++)
        {
            fact *= i;
        }
        Console.WriteLine("Factorial of " + num + " is: " + fact);
    }   
}