class Program
{
    public static void Main(string[] args)
    {
        // Create instance of program
        Program program = new Program();

        // Test cases
        string testString1 = "dcab";
        IList<IList<int>> testPairs1 = new List<IList<int>>()
        {
            new List<int>() { 0, 3 },
            new List<int>() { 1, 2 }
        };

        string testString2 = "dcab";
        IList<IList<int>> testPairs2 = new List<IList<int>>()
        {
            new List<int>() { 0, 3 },
            new List<int>() { 1, 2 },
            new List<int>() { 0, 2 }
        };

        string testString3 = "cba";
        IList<IList<int>> testPairs3 = new List<IList<int>>()
        {
            new List<int>() { 0, 1 },
            new List<int>() { 1, 2 }
        };

        // Output
        Console.WriteLine("Test 1:");
        Console.WriteLine("Input:");
        Console.WriteLine("String: " + testString1);
        Console.Write("Pairs: ");
        program.printPairs(testPairs1);
        Console.WriteLine("Result: " + program.SmallestStringWithSwaps(testString1, testPairs1));
        Console.WriteLine("Expected: bacd");
        Console.WriteLine();

        Console.WriteLine("Test 2:");
        Console.WriteLine("Input:");
        Console.WriteLine("String: " + testString2);
        Console.Write("Pairs: ");
        program.printPairs(testPairs2);
        Console.WriteLine("Result: " + program.SmallestStringWithSwaps(testString2, testPairs2));
        Console.WriteLine("Expected: abcd");
        Console.WriteLine();

        Console.WriteLine("Test 3:");
        Console.WriteLine("Input:");
        Console.WriteLine("String: " + testString3);
        Console.Write("Pairs: ");
        program.printPairs(testPairs3);
        Console.WriteLine("Result: " + program.SmallestStringWithSwaps(testString3, testPairs3));
        Console.WriteLine("Expected: abc");
        Console.WriteLine();
    }

    // Helper method to print pairs
    public void printPairs(IList<IList<int>> pairs)
    {
        Console.Write("[");
        for (int i = 0; i < pairs.Count; i++)
        {
            Console.Write("[");
            for (int j = 0; j < pairs[i].Count; j++)
            {
                Console.Write(pairs[i][j]);
                if (j < pairs[i].Count - 1)
                    Console.Write(", ");
            }
            Console.Write("]");
            if (i < pairs.Count - 1)
                Console.Write(", ");
        }
        Console.Write("]");

        // New line after printing pairs
        Console.WriteLine();
    }

    public string SmallestStringWithSwaps(string s, IList<IList<int>> pairs)
    {
        // Linked list to store indices that need to be visited
        LinkedList<int> toVisit = new LinkedList<int>();

        // List to keep track of visited indices
        List<bool> visited = Enumerable.Repeat(false, s.Length).ToList();

        // List to store all connected groups
        List<List<int>> connectedGroups = new List<List<int>>();

        // Create an adjacency list
        List<List<int>> adjacencyList = new List<List<int>>();

        // Create an empty list for every index
        for (int i = 0; i < s.Length; i++)
        {
            adjacencyList.Add(new List<int>());
        }

        // Populate the adjacency list
        foreach (IList<int> pair in pairs)
        {
            int index1 = pair[0];
            int index2 = pair[1];

            adjacencyList[index1].Add(index2);
            adjacencyList[index2].Add(index1);
        }

        for (int i = 0; i < s.Length; i++)
        {
            if (!visited[i])
            {
                // Create a new connected group
                List<int> connectedIndices = new List<int>();

                toVisit.AddLast(i);
                visited[i] = true;

                while (toVisit.Count > 0)
                {
                    // Get the first index
                    int current = toVisit.First.Value;

                    // Add it to the connected indices list
                    connectedIndices.Add(current);

                    // Remove it from the linked list
                    toVisit.RemoveFirst();

                    // Visit all its neighbors
                    foreach (int neighbor in adjacencyList[current])
                    {
                        if (!visited[neighbor])
                        {
                            toVisit.AddLast(neighbor);
                            visited[neighbor] = true;
                        }
                    }
                }

                // Store the completed connected group
                connectedGroups.Add(connectedIndices);
            }
        }

        // Convert the string into a character array
        char[] charArray = s.ToCharArray();

        // Loop through each connected group
        foreach (List<int> group in connectedGroups)
        {
            // Sort the indices
            group.Sort();

            // Extract the characters
            char[] characters = group.Select(i => charArray[i]).ToArray();

            // Sort the characters
            Array.Sort(characters);

            // Place the characters back into charArray
            for (int i = 0; i < group.Count; i++)
            {
                charArray[group[i]] = characters[i];
            }

        }

        return new string(charArray);
    }
}