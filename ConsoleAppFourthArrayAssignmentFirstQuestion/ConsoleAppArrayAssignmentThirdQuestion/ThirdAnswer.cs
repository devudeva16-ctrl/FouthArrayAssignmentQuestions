namespace ConsoleAppArrayAssignmentThirdQuestion
{
    internal class ThirdAnswer
    {
        static void Main(string[] args)
        {
            Console.Write("Enter array size: ");
            int size = int.Parse(Console.ReadLine());          
            // read size

            int[] numbers = new int[size];                     
            // main array
            int[] evenArray = new int[size];                   
            // store even
            int[] oddArray = new int[size];                    
            // store odd

            int evenIndex = 0;
            int oddIndex = 0;

            Console.WriteLine("Enter numbers:");
            for (int index = 0; index < size; index++)
            {
                numbers[index] = int.Parse(Console.ReadLine()); 
                // get element

                if (numbers[index] % 2 == 0)                   
                    // check even
                    evenArray[evenIndex++] = numbers[index];
                else                                            
                    // check odd
                    oddArray[oddIndex++] = numbers[index];
            }

            Console.WriteLine("Even Numbers:");
            for (int i = 0; i < evenIndex; i++)
                Console.Write(evenArray[i] + " ");

            Console.WriteLine("\nOdd Numbers:");
            for (int i = 0; i < oddIndex; i++)
                Console.Write(oddArray[i] + " ");

            Console.ReadKey();
        }
    }
}
