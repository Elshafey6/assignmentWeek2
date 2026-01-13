using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;

namespace assignmentWeek2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("    Hallo sur ^_^  ");
            Console.WriteLine("P - Print numbers");
            Console.WriteLine("A - Add a number");
            Console.WriteLine("R - Remove number");//زياده
            Console.WriteLine("M - Display mean of the numbers");
            Console.WriteLine("S - Display the smallest number");
            Console.WriteLine("L - Display the largest number");
            Console.WriteLine("F - Search for number");
            Console.WriteLine("C - Clear the list");
            Console.WriteLine("O - Sort the list");//زياده
            Console.WriteLine("Q - Quit");
            List<int> numbers = new List<int>();
            char input ;
            do
            {
             
                Console.WriteLine("Enter your choice by letter: ");
                input = Convert.ToChar(Console.ReadLine().ToUpper());

                switch (input)
                {
                    case 'P':
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("[] - the list is empty");
                        }
                        else
                        {
                            for (int i = 0; i < numbers.Count; i++)
                            {
                                Console.WriteLine($"[{numbers[i]}]");
                            }
                        }
                        Console.WriteLine("====================================================");
                        break;

                    case 'A':

                        Console.WriteLine("if want to add number to list enter 'Y'..");
                        char cont = Convert.ToChar(Console.ReadLine().ToUpper());

                        while (cont == 'Y')
                        {
                            Console.WriteLine("Enter item");
                            int item = Convert.ToInt32(Console.ReadLine());

                            if (numbers.Contains(item))
                            {
                                Console.WriteLine("This number already exists -_- ");
                            }
                            else
                            {
                                numbers.Add(item);
                                Console.WriteLine($"{item} is added");
                            }

                            Console.WriteLine("To continue choose 'Y' or Enter any char if you finish ^_^");
                            cont = Convert.ToChar(Console.ReadLine().ToUpper());
                        }

                        Console.WriteLine("====================================================");

                        break;

                    case 'R':
                        Console.WriteLine("Enter number you want to remove: ");
                        int rNum = Convert.ToInt32(Console.ReadLine());
                        if (numbers.Contains(rNum))
                        {
                            numbers.Remove(rNum);
                            Console.WriteLine($"{rNum} is removed from the list..");
                        }
                        else
                        {
                            Console.WriteLine($"{rNum} is not found in the list..");
                        }
                        Console.WriteLine("====================================================");
                        break;

                    case 'M':
                        int sum = 0;
                        if (numbers.Count > 0)
                        {
                            for (int i = 0; i < numbers.Count; i++)
                            {
                                sum += numbers[i];
                            }
                        }
                        else
                        {
                            Console.WriteLine("Unable to calculate the mean - no data");
                        }

                        Console.WriteLine($"The mean is {sum / numbers.Count}");
                        Console.WriteLine("====================================================");
                        break;
                    case 'S':
                        int smallest = numbers[0];
                        if (numbers.Count != 0)
                        {
                            for (int i = 0; i < numbers.Count; i++)
                            {
                                if (numbers[i] < smallest)
                                {
                                    smallest = numbers[i];
                                }
                            }
                            Console.WriteLine($"The smallest number is {smallest} ..");
                        }
                        else
                        {
                            Console.WriteLine("Unable to calculate the mean - no data");
                        }
                        Console.WriteLine("====================================================");
                        break;

                    case 'L':
                        int largest = numbers[0];
                        if (numbers.Count != 0)
                        {
                            for (int i = 0; i < numbers.Count; i++)
                            {
                                if (numbers[i] > largest)
                                {
                                    largest = numbers[i];
                                }
                            }
                            Console.WriteLine($"The largest number is {largest} ..");
                        }
                        else
                        {
                            Console.WriteLine("Unable to calculate the mean - no data");
                        }
                        Console.WriteLine("====================================================");
                        break;

                    case 'F':
                        Console.WriteLine("Enter number to search for: ");
                        int sNum = Convert.ToInt32(Console.ReadLine());
                        bool found = false;
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            if (numbers[i] == sNum)
                            {
                                found = true;
                                break;
                            }
                        }
                        if (found)
                        {
                            Console.WriteLine($"{sNum} was found in the list and it's index is {numbers.IndexOf(sNum)}.");
                        }
                        else
                        {
                            Console.WriteLine($"{sNum} was not found in the list and it's index is {numbers.IndexOf(sNum)}.");
                        }
                        Console.WriteLine("====================================================");
                        break;

                    case 'C':
                        numbers.Clear();
                        Console.WriteLine("The list has been cleared.");
                        Console.WriteLine("====================================================");
                        break;

                    case 'O':
                        for (int i = 0; i < numbers.Count - 1; i++)
                        {
                            for (int j = i + 1; j < numbers.Count; j++)
                            {
                                if (numbers[i] > numbers[j])
                                {
                                    int temp = numbers[i];
                                    numbers[i] = numbers[j];
                                    numbers[j] = temp;
                                }
                            }
                        }
                        Console.WriteLine("The list has been sorted.");
                        Console.WriteLine("====================================================");
                        break;

                    case 'Q':
                        Console.WriteLine("Goodbye..^_^");
                        break;

                    default:
                        Console.WriteLine("Unknown selection, please try again..");
                        break;

                }
            } while (input != 'Q' );
        }
    }
}
