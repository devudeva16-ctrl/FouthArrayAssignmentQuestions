namespace ConsoleAppFourthArrayAssignmentFourthQuestion
{
    internal class FourthAnswer
    {
        static void Main(string[] args)
        {
            Console.Write("Enter array size: ");
            int size = int.Parse(Console.ReadLine());      
            // read size

            int[] numbers = new int[size];

            Console.WriteLine("Enter elements:");
            for (int index = 0; index < size; index++)
                numbers[index] = int.Parse(Console.ReadLine());

            // sorting manually
            for (int i = 0; i < size; i++)
            {
                for (int j = i + 1; j < size; j++)
                {
                    if (numbers[i] < numbers[j])             
                        // check bigger value
                    {
                        int temp = numbers[i];               
                        // swap
                        numbers[i] = numbers[j];
                        numbers[j] = temp;
                    }
                }
            }

            Console.WriteLine("Array in descending order:");
            for (int i = 0; i < size; i++)
                Console.Write(numbers[i] + " ");

            Console.ReadKey();
        }
    }
}
