namespace ConsoleAppFourthArrayAssignmentFifthQuestion
{
    internal class FifthAnswer
    {
        static void Main(string[] args)
        {
            Console.Write("Enter size: ");
            int size = int.Parse(Console.ReadLine());           
            // read size

            int[] numbers = new int[size + 1];                  
            // +1 for new value

            Console.WriteLine("Enter sorted array elements:");
            for (int i = 0; i < size; i++)
                numbers[i] = int.Parse(Console.ReadLine());    
            // read numbers

            Console.Write("Enter value to insert: ");
            int newValue = int.Parse(Console.ReadLine());      
            // value to insert

            int position = size - 1;

            // shifting elements
            while (position >= 0 && numbers[position] > newValue)
            {
                numbers[position + 1] = numbers[position];
                position--;
            }

            numbers[position + 1] = newValue;                  
            // insert value

            Console.WriteLine("Array after insertion:");
            for (int i = 0; i <= size; i++)
                Console.Write(numbers[i] + " ");

            Console.ReadKey();
        }
    }

}
