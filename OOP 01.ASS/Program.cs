using Common;
using System.ComponentModel.Design;

using System;
namespace OOP_01.ASS
{
    public class Program
    {
        static void Main(string[] args)
        {
            #region Some we take in the culuture
            //Product Product = new Product()
            //{
            //    Id = 5,
            //    Name = "Mona",
            //    Description = "Test",
            //    Price = 5000,
            //    count = 5,
            //};

            //Type_A type_A = new Type_A();
            //type_A.z = 5;

            ////Enum
            ////Example01
            //Person Person01 = new Person();
            //Person01.ID = 3;
            //Person01.Name = "Mona";
            ////Person01.Gender = "female"; نعملها enum احسن و يختار لوحده
            //Person01.gender = GenderEnum.female;

            //Grades Grd01 = new Grades();
            //Console.WriteLine(Grd01);
            //Grd01 = Grades.A;
            //if (Grd01 == Grades.A || Grd01 == Grades.B)

            //    Console.WriteLine("BRAVO!");
            //else
            //    Console.WriteLine(":(");

            //Console.WriteLine("================");

            ////Example02 
            //Student std01 = new Student()
            //{
            //    Id = 5,
            //    Name = "mona",
            //    gender = GenderEnum.female,
            //    Grade = Grades.A,
            //    Branch = Branches.Dokki,
            //};


            //Student std02 = new Student()
            //{
            //   Console.WriteLine("pls enter std data");
            //   do
            //    Console.WriteLine("id");
            //    isparsed=int.TryParse


            //}
            #endregion

            #region Q1 - Print all days of Week using Enum
            foreach (var day in Enum.GetValues(typeof(WeekDays)))
                {
                    Console.WriteLine(day);
                }
                #endregion


                #region Q2 - Display array of Persons
                Person02[] persons = new Person02[3];
                persons[0] = new Person02 { Name = "Ali", Age2 = 25 };
                persons[1] = new Person02 { Name = "Mona", Age2 = 30 };
                persons[2] = new Person02 { Name = "Sara", Age2 = 22 };

                Console.WriteLine("\n--- Persons Details ---");
                foreach (var p in persons)
                {
                    Console.WriteLine($"Name: {p.Name}, Age: {p.Age}");
                }
                #endregion


                #region Q3 - Season months
                Console.Write("\nEnter season name (Spring/Summer/Autumn/Winter): ");
                string input = Console.ReadLine();
                if (Enum.TryParse(input, true, out Season season))
                {
                    switch (season)
                    {
                        case Season.Spring:
                            Console.WriteLine("March to May");
                            break;
                        case Season.Summer:
                            Console.WriteLine("June to August");
                            break;
                        case Season.Autumn:
                            Console.WriteLine("September to November");
                            break;
                        case Season.Winter:
                            Console.WriteLine("December to February");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid season name.");
                }
                #endregion


                #region Q4 - Permissions Enum usage
                Permissions userPermissions = Permissions.Read | Permissions.Write;
                Console.WriteLine($"\nInitial Permissions: {userPermissions}");

                // Add Delete permission
                userPermissions |= Permissions.Delete;
                Console.WriteLine($"After adding Delete: {userPermissions}");

                // Remove Write permission
                userPermissions &= ~Permissions.Write;
                Console.WriteLine($"After removing Write: {userPermissions}");

                // Check if Execute exists
                bool hasExecute = (userPermissions & Permissions.Execute) == Permissions.Execute;
                Console.WriteLine($"Has Execute? {hasExecute}");
                #endregion


                #region Q5 - Colors primary check
                Console.Write("\nEnter a color name: ");
                string colorInput = Console.ReadLine();
                if (Enum.TryParse(colorInput, true, out Colors color))
                {
                    if (color == Colors.Red || color == Colors.Green || color == Colors.Blue)
                    {
                        Console.WriteLine($"{color} is a primary color.");
                    }
                    else
                    {
                        Console.WriteLine($"{color} is NOT a primary color.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid color name.");
                }
                #endregion


                #region Q6 - Distance between 2 points
                Point p1 = new Point { X = 0, Y = 0 };
                Point p2 = new Point { X = 3, Y = 4 };

                double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) +
                                            Math.Pow(p2.Y - p1.Y, 2));
                Console.WriteLine($"\nDistance between points = {distance}");
                #endregion


                #region Q7 - Oldest person
                Person02[] persons2 = new Person02[3];
                for (int i = 0; i < persons2.Length; i++)
                {
                    Console.Write("Enter Name: ");
                    persons2[i].Name = Console.ReadLine();

                    Console.Write("Enter Age: ");
                    persons2[i].Age2 = int.Parse(Console.ReadLine());
                }

                Person02 oldest = persons2[0];
                foreach (var p in persons)
                {
                    if (p.Age > oldest.Age)
                        oldest = p;
                }

                Console.WriteLine($"\nOldest Person: {oldest.Name}, Age: {oldest.Age2}");
            #endregion
           
        }
    }
    }





      



      
        
    

