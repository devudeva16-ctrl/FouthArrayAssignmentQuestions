namespace ConsoleAppFourthArrayAssignmentSeventhQuestion
{
    internal class SeventhAnswer
    {
        static void Main(string[] args)
        {
            Console.Write("Enter size: ");
            int size = int.Parse(Console.ReadLine());          
            // read the size of array

            int[] numbers = new int[size];                     
            // create array

            Console.WriteLine("Enter numbers:");
            for (int i = 0; i < size; i++)
                numbers[i] = int.Parse(Console.ReadLine());    
            // read values into array

            // sorting array in ascending order
            for (int i = 0; i < size; i++)
            {
                for (int j = i + 1; j < size; j++)
                {
                    if (numbers[i] > numbers[j])               
                        // compare values
                    {
                        int temp = numbers[i];                 
                        // swap numbers
                        numbers[i] = numbers[j];
                        numbers[j] = temp;
                    }
                }
            }

            Console.WriteLine("Second smallest element = " + numbers[1]); 
            // second smallest will be at index 1
            Console.ReadKey();                                            

        }
    }
}
