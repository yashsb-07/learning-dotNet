using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace learning_dotNet
{
    internal class Program
    {
        static void Greet()
        {
            Console.WriteLine("Good Morning!");
        }

        static float Average(int a, int b, int c)
        {
            float sum = a + b + c;
            return sum / 3;
        }
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello Sakshi");
            //Console.Write("I love you");
            //Console.WriteLine(" Hello Yash");

            //Data Types

            //int a = 10;
            //float b = 10.5F;
            //char c = 'C';
            //string d = "Hello Yash";
            //double e = 12.5D;
            //Console.WriteLine(a);
            //Console.WriteLine(b);
            //Console.WriteLine(c);
            //Console.WriteLine(d);
            //Console.WriteLine(e);

            /* Type Casting - There are two types of type casting
    
              1. Implicit - char to int to long to float to double
              2. Explicit - int a = (int) 3.5;

            */

            //int a = 1;
            //float b = a;
            //double c = b;
            //int x = 'y';
            //Console.WriteLine(a);
            //Console.WriteLine(b);
            //Console.WriteLine(c);
            //Console.WriteLine(x);

            // Taking User Input

            //Console.Write("Enter your name:");
            //string name = Console.ReadLine();
            //Console.WriteLine("Hey" + " " + name);

            //Console.WriteLine("How many candies do you want?");
            //string can = Console.ReadLine();
            //Console.WriteLine("You will get 4 four candies:" + " " + (Convert.ToInt32(can) + 4));

            // Operators in C#

            // 1.Arithmetic

            //int a = 5;
            //int b = 3;
            //Console.WriteLine(a + b);
            //Console.WriteLine(a - b);
            //Console.WriteLine(a * b);
            //Console.WriteLine(a / b);
            //Console.WriteLine(a % b);

            // 2.Assignment

            //int a = 5;
            //int b = a;
            //b += 4;
            //b -= 4;
            //b *= 4;
            //b /= 4;
            //Console.WriteLine(b);

            // 3. Logical Operator

            //Console.WriteLine(true && false);
            //Console.WriteLine(true && true);
            //Console.WriteLine(false && false);

            //Console.WriteLine(true || false);
            //Console.WriteLine(true || true);
            //Console.WriteLine(false || false);
            //Console.WriteLine(!true);
            //Console.WriteLine(!false);

            //4. Comparison Operator

            //Console.WriteLine(5 > 4);
            //Console.WriteLine(5 >= 4);
            //Console.WriteLine(5 <= 4);
            //Console.WriteLine(5 < 4);
            //Console.WriteLine(5 != 4);
            //Console.WriteLine(5 == 4);

            //int a = Math.Max(1, 7);
            //double b = Math.Sqrt(36);
            //Console.WriteLine(a);
            //Console.WriteLine(b);


            // String Interpolation 

            //Console.Write("Enter your name: ");
            //string name = Console.ReadLine();
            //Console.Write("Enter your age: ");
            //int age = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine($"Hello {name}. Your age is {age}.");

            // Conditional Statements

            //int age = 8;
            //if (age > 18)
            //{
            //    Console.WriteLine("You can vote");
            //} 
            //else
            //{
            //    Console.WriteLine("You can not vote");
            //}

            // Switch Case

            //int age = 18;

            //switch (age)
            //{
            //    case 18:
            //        Console.WriteLine("You can vote!");
            //        break;

            //    case 20:
            //        Console.WriteLine("You are 20.");
            //        break;

            //    default:
            //        Console.WriteLine("Enjoy");
            //        break;

            //}

            // Loops

            // 1. While Loop

            //int i = 0;

            //while (i < 50)
            //{
            //    Console.WriteLine(i+1);
            //    i++;
            //}

            // 2. do while loop

            //int i = 0;

            //do
            //{
            //    Console.WriteLine(i + 1);
            //    i++;
            //} while (i > 50);

            // 3. for loop

            //for (int i = 0; i < 5; i++)
            //{
            //    Console.WriteLine(i + 1);
            //}

            //Greet();
            //Greet();
            //Greet();

            //Console.WriteLine(Average(2, 6, 8));

            // OOP's - Classes and Objects

            Player tommy = new Player();
            Console.WriteLine(tommy.getHealth());
            tommy.setHealth(59);
            Console.WriteLine(tommy.getHealth());


            Console.ReadLine();

        }

    }
}
