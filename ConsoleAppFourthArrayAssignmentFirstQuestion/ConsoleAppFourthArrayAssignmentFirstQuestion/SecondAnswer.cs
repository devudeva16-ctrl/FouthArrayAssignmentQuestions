namespace ConsoleAppFourthArrayAssignmentSecondQuestion
{
    internal class SecondAnswer
    {
        static void Main(string[] args)
        {
            Console.Write("Enter array size: ");
            int size = int.Parse(Console.ReadLine());          
            // read size

            int[] numbers = new int[size];                      
            // create array

            Console.WriteLine("Enter array elements:");
            for (int index = 0; index < size; index++)
            {
                numbers[index] = int.Parse(Console.ReadLine());
                // read values
            }

            int maximumValue = numbers[0];                     
            // assume first as max
            int minimumValue = numbers[0];                      
            // assume first as min

            for (int index = 1; index < size; index++)
            {
                if (numbers[index] > maximumValue)              
                    // check max
                    maximumValue = numbers[index];

                if (numbers[index] < minimumValue)             
                    // check min
                    minimumValue = numbers[index];
            }

            Console.WriteLine("Maximum Value = " + maximumValue);
            Console.WriteLine("Minimum Value = " + minimumValue);
            Console.ReadKey();
        }
    }
}