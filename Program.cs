namespace DotNetInternshipTest
{
    class Program
    {
        static void Main(string[] args)
        {
            string name = "John Doe";
            int age = 25;
            bool isAdmin = true;

            Console.WriteLine("Task 1:");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Is Admin: {isAdmin}\n");



            Console.WriteLine("Task 2:");
            Console.Write("Enter an integer: ");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number % 2 == 0)
            {
                Console.WriteLine("Even");
            }
            else
            {
                Console.WriteLine("Odd");
            }
            Console.WriteLine();

            


            Console.WriteLine("Task 3:");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i + "\n");
            }


            
            Console.WriteLine("Task 4:");
            int[] numbers = { 2, 4, 6, 8, 10 };
            int sum = 0;

            foreach (int n in numbers)
            {
                Console.WriteLine(n);
                sum += n;
            }
            Console.WriteLine($"Sum of array elements: {sum}");
            Console.WriteLine();

            

            Console.WriteLine("Task 5:");
            Greet("Alice");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }


        static void Greet(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }
    }
}
