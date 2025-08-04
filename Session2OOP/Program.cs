using System.ComponentModel;
using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Session2OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1

            /*Define a struct "Person" with properties "Name" and "Age". Create an array of three "Person" 
            objects and populate it with data.Then, write a C# program to display the details of all the
            persons in the array.*/

            /*Person[] arr = new Person[5];

            arr[0] = new Person("Mootaaz", 20);
            arr[1] = new Person("Mohamed", 60);
            arr[2] = new Person("Yassin", 24);
            arr[3] = new Person("Mostafa", 23);
            arr[4] = new Person("Ahmed", 32);

            Console.WriteLine("List of Persons: ");
            for(int i = 0; i < arr.Length; ++i)
            {
                Console.WriteLine($"Person {i+1}");
                Console.WriteLine($"Name: {arr[i].name} and his age is {arr[i].age}");
                Console.WriteLine();
            }*/

            #endregion

            #region Q2

            /*Create a struct called "Point" to represent a 2D point with properties "X" and   "Y". Write a C#
            program that takes two points as input from the user and calculates the distance between them.*/

            /*double x, y, xx, yy;

            Console.Write("Enter Point 1 X value: ");
            double.TryParse(Console.ReadLine(), out x);

            Console.Write("Enter Point 1 Y value: ");
            double.TryParse(Console.ReadLine(), out y);

            Console.Write("Enter Point 2 X value: ");
            double.TryParse(Console.ReadLine(), out xx);

            Console.Write("Enter Point 2 Y value: ");
            double.TryParse(Console.ReadLine(), out yy);

            Point p1 = new Point(x, y);
            Point p2 = new Point(xx, yy);

            Console.Clear();
            Console.WriteLine($"The Distance between points is : {Math.Sqrt(Math.Pow(p2.x - p1.x, 2) + Math.Pow(p2.y - p1.y, 2))}");*/

            #endregion

            #region Q3

            /*Create a struct called "Person" with properties "Name" and "Age". Write a C# program that takes details
            of 3 persons as input from the user and displays the name and age of the oldest person.*/

            /*Person[] arr = new Person[3];
            int age = 0;

            for(int i = 0; i< arr.Length; ++i)
            {
                Console.Write($"Enter the {i+1} Person name: ");
                arr[i].name = Console.ReadLine()!;

                Console.Write($"Enter the {i + 1} Person Age: ");
                int.TryParse(Console.ReadLine(), out arr[i].age);

                if (arr[i].age > age)
                    age = arr[i].age;
            }

            Console.Clear();*/

            //Way1 
            /*for (int i = 0; i < arr.Length; ++i)
            {
                if(age == arr[i].age)
                {
                    Console.WriteLine($"The Oldest Person name is {arr[i].name} and his age is {arr[i].age}");
                    break;
                }
                    
            }*/

            //Way2
            /*Person Old = arr[0];
            for (int i = 1; i < arr.Length; ++i)
            {
                if(arr[i].age > Old.age)
                {
                    Old = arr[i];
                }
            }
            Console.WriteLine($"The Oldest Person name is {Old.name} and his age is {Old.age}");*/


            #endregion

            #region Q4

            //Create a struct named Rectangle that represents a rectangle with the following fields

            /*Rectangle rect = new Rectangle();
            int c;
            do
            {
                Console.WriteLine("1. Set Rectangle Values");
                Console.WriteLine("2. Display Rectangle Information");
                Console.WriteLine("3. Get the area of Rectangle");
                Console.WriteLine("0. Exit");
                Console.Write("Enter the choice number : ");
                int.TryParse(Console.ReadLine(), out c);

                switch (c)
                {
                    case 1:
                        rect.SetValues();
                        break;

                    case 2:
                        rect.DisplayInfo();
                        break;

                    case 3:
                        rect.GetArea();
                        break;

                    case 0:
                        break;
                }
            } while (c != 0);*/
            

            #endregion
        }
    }
}
