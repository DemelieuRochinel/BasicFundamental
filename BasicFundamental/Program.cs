using System;
using System.Security.Cryptography.X509Certificates;

namespace BasicFundamental
{
    partial class Program
    {
        public static void Main(string[] args)
        {
            //Wirte a program to continue asking the user for a name


            //Exo1();
            //Exo2();
            //Numbers();
            //Num();
            //CommaNum();
            WorkWithDate();


        }

        public static void Exo1()
        {
            var names = new List<string>();

            while (true)
            {
                Console.Write("Please Enter you name Or hit Enter to Quit: ");
                string name = Console.ReadLine();

                if (String.IsNullOrEmpty(name))
                    break;
                names.Add(name);
            }

            if (names.Count > 2)
                Console.WriteLine("{0}, {1} and {2} others like you post", names[0], names[1], names.Count - 2);
            else if (names.Count == 2)
                Console.WriteLine("{0} and {1} like your post", names[0], names[1]);
            else if (names.Count == 1)
                Console.WriteLine("{0} likes your post", names[0]);
            else
            {

                Console.WriteLine();
            }
        }


        public static void Exo2()
        {
            Console.Write("Enter you name: ");
            string name = Console.ReadLine();

            var array = new char[name.Length];
            for(var i = name.Length;  i > 0; i--)
            {
                array[name.Length - i] = name[i - 1];
            }
            var reversed = new string(array);
            Console.WriteLine("Here is the reverse of my name: " +reversed);
            
        }

        public static void Numbers()
        {

            var numbers = new List<int>();

            while (numbers.Count != 5)
            {
                Console.Write("Enter numbers: ");
                int number = Convert.ToInt32(Console.ReadLine());

                if (numbers.Contains(number))
                    Console.WriteLine("ERROR");
                else
                    numbers.Add(number);
            }
            Console.WriteLine("Number of Items "+numbers.Count);
           
            numbers.Sort();
            foreach(var num in numbers)
            {
                Console.Write(num + "\t");
            }
            
        }

        public static void Num()
        {
            var nums = new List<int>();

            while (true)
            {
                Console.Write("Enter a number or Q to exit: ");
                var input = Console.ReadLine().ToLower();

                if (input == "q")
                    break;
                nums.Add(Convert.ToInt32(input));
            }
            var uniques = new List<int>();
            
            foreach(var num in nums)
            {
                if (!uniques.Contains(num))
                {
                    uniques.Add(num);
                }
            }
            Console.WriteLine("Unique numbers: ");
            foreach(var num in uniques)
                Console.WriteLine(num);
        }

        public static void CommaNum()
        {
            string[] elements;

            while (true)
            {
                Console.WriteLine("Enter numbers separated with comma: ");
                var input = Console.ReadLine();

                if (!String.IsNullOrEmpty(input))
                {
                    elements = input.Split(',');
                    if(elements.Length >= 5)
                        break;
                }
                Console.WriteLine("Invalid List");
            }
            var numbers = new List<int>();

            foreach(var number in elements)
                numbers.Add(Convert.ToInt32(number));

            var smallests = new List<int>();
            while(smallests.Count < 3)
            {
                var min = numbers[0];

                foreach(var number in numbers)
                {
                    if(number < min)
                        min = number;
                }
                smallests.Add(min);
                numbers.Remove(min);

            }
            Console.WriteLine("The 3 smallests numbers are :" );
            foreach(var number in numbers)
            {
                Console.WriteLine(number);
            }

        }







    }
}