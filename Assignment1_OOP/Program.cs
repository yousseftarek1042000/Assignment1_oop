using Common;
using System.ComponentModel.Design;
using System.IO.Pipes;
using System.Runtime.InteropServices;

namespace Assignment1_OOP
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            #region 1- Create an enum called "WeekDays" with the days of the week (Monday to Sunday) as its members. Then, write a C# program that prints out all the days of the week using this enum.

            //Console.WriteLine("Days of week");

            //foreach(WeekDays day in Enum.GetValues(typeof(WeekDays)))
            //{
            //    Console.WriteLine(day);
            //}
            //Console.ReadLine();

            #endregion

            #region 2- Define a struct "Person" with properties "Name" and "Age". Create an array of three "Person" objects and populate it with data. Then, write a C# program to display the details of all the persons in the array.
            //Person[] people = new Person[3];

            //people[0] = new Person("Ahmed", 25);
            //people[1] = new Person("Youssef", 26);
            //people[2] = new Person("Mohamed", 27);

            //Console.WriteLine("Details person");

            //foreach(Person person in people)
            //{
            //    Console.WriteLine($"Name: {person.Name}: {person.Age}");
            //}
            #endregion

            #region 3- Create an enum called "Seas on" with the four seasons (Spring, Summer, Autumn, Winter) as its members. Write a C# program that takes a season name as input from the user and displays the corresponding month range for that season. Note range for seasons ( spring march to may , summer june to august , autumn September to November , winter December to February)

            //Console.WriteLine("Please enter season (Spring, Summer,Autumn,Winter):");
            //Season season;
            //bool isprime = true;
            //do
            //{
            //    string input = Console.ReadLine();

            //    if(Enum.TryParse(input, true, out season))
            //    {
            //        isprime = true;

            //        switch (season)
            //        {
            //            case Season.Spring:
            //                Console.WriteLine("spring march to may");
            //                break;
            //            case Season.Summer:
            //                Console.WriteLine("summer june to august");
            //                break;
            //            case Season.Winter:
            //                Console.WriteLine("winter December to February");
            //                break;
            //            case Season.Autumn:
            //                Console.WriteLine("autumn September to November");
            //                break;

            //            default:
            //                Console.WriteLine("Invalid season");
            //                 break;
            //        }

            //    }
            //    else
            //    {
            //        Console.WriteLine("Invalid input, please try again.");
            //    }

            //}while (isprime);

            #endregion

            #region 4- Assign the following Permissions (Read, write, Delete, Execute) in a form of Enum.

            //Permission usePermission = Permission.None;

            //usePermission |= Permission.Read;
            //usePermission |= Permission.Write;

            //Console.WriteLine("Current permission: " + usePermission);

            //usePermission &= ~Permission.Write;

            //Console.WriteLine("After removing write: " + usePermission);

            //if((usePermission & Permission.Read) == Permission.Read)
            //{
            //    Console.WriteLine("Read permission exsist");
            //}
            //else
            //{
            //    Console.WriteLine("Read permission not found");

            //}

            //if((usePermission & Permission.Execute) == Permission.Execute)
            //{
            //    Console.WriteLine("Execute permission exsist");
            //}
            //else
            //{
            //    Console.WriteLine("Execute permission not found");
            //}


            #endregion

            #region 5- Create an enum called "Colors" with the basic colors (Red, Green, Blue) as its members. Write a C# program that takes a color name as input from the user and displays a message indicating whether the input color is a primary color or not.

            //Color useColor;


            //string input;
            //bool IsPrime = true;
            //do
            //{
            //    Console.WriteLine("Enter your color");
            //    input = Console.ReadLine();

            //    if (Enum.TryParse(input, true, out useColor))
            //    {
            //        Console.WriteLine($"{useColor} is a primary");

            //    }
            //    else
            //    {
            //        Console.WriteLine("Is not primary color");
            //    }


            //} while (IsPrime);


            #endregion

            #region 6- Create a struct called "Point" to represent a 2D point with properties "X" and "Y". Write a C# program that takes two points as input from the user and calculates the distance between them.

            //Point p1, p2;

            //Console.WriteLine("Enter X for point 1");
            //p1.X = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Enter Y for point 1");
            //p1.Y = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Enter X for point 2");
            //p2.X = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Enter Y for point 2");
            //p2.Y = Convert.ToDouble(Console.ReadLine());

            //double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
            //Console.WriteLine($"The distance between the two points is: {distance}");


            #endregion


            #region 7- Create a struct called "Person" with properties "Name" and "Age". Write a C# program that takes details of 3 persons as input from the user and displays the name and age of the oldest person.

            //Persons[] person = new Persons[3];

            //for(int i = 0; i< person.Length; i++)
            //{
            //    Console.WriteLine("Enter person name: ");
            //    person[i].Name = Console.ReadLine();

            //    Console.WriteLine("Enter person age: ");

            //    person[i].Age = Convert.ToInt32(Console.ReadLine());

            //}
            //Persons oldest = person[0];

            //for(int i = 0; i< person.Length;i++)
            //{
            //    if (person[i].Age > oldest.Age)
            //    {
            //        person[i] = oldest;
            //    }
            //}

            //Console.WriteLine($"\nThe oldest person is: {oldest.Name}, Age: {oldest.Age}");

            #endregion


        }
    }
}
