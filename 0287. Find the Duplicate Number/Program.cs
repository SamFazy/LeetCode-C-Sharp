class Program
{
    public static void Main(string[] args)
    {
        // Create instance of program
        Program program = new Program();

        // Create test cases
        int[] test1 = { 1, 3, 4, 2, 2 };

        int[] test2 = { 3, 1, 3, 4, 2 };

        int[] test3 = { 3, 3, 3, 3, 3 };

        //Output
        Console.WriteLine("Test 1:");
        Console.Write("Input: Nums = ");
        program.PrintIntArray(test1);
        Console.Write("Output: ");
        Console.WriteLine(program.FindDuplicate(test1));
        Console.WriteLine("Expected: 2\n");

        Console.WriteLine("Test 2:");
        Console.Write("Input: Nums = ");
        program.PrintIntArray(test2);
        Console.Write("Output: ");
        Console.WriteLine(program.FindDuplicate(test2));
        Console.WriteLine("Expected: 3\n");

        Console.WriteLine("Test 3:");
        Console.Write("Input: Nums = ");
        program.PrintIntArray(test3);
        Console.Write("Output: ");
        Console.WriteLine(program.FindDuplicate(test3));
        Console.WriteLine("Expected: 3\n");
    }

    // Prints int array
    public void PrintIntArray(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (i == array.Length - 1)
                Console.WriteLine(array[i]);
            else
                Console.Write(array[i] + ", ");
        }
    }

    public int FindDuplicate(int[] nums)
    {
        // Create dictionary object
        Dictionary<int, int> numFreqCount = new Dictionary<int, int>();

        // Loop through all numbers
        for (int i = 0; i < nums.Count(); i++)
        {
            // Checks if the number exists in the current dictionary
            if (numFreqCount.ContainsKey(nums[i]))
            {
                numFreqCount[nums[i]]++;
            }
            else
            {
                numFreqCount.Add(nums[i], 1);
            }

            // Check if current int is a duplicate
            if (numFreqCount.TryGetValue(nums[i], out int count))
            {
                if (count > 1)
                    return nums[i];
            }
        }

        return 0;
    }
}