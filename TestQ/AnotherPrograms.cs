using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static LinkedList;

namespace TestQ
{
    public class AnotherPrograms
    {
        private static int TestBinarySearch(int n, int[] arr)
        {
            // var data = new int[] { 1, 3, 4, 5, 6, 7, 8, 9, 11 };
            int len = arr.Length;
            int left = 0;
            int right = len - 1;
            if (n == arr[len / 2]) { return len / 2; }
            else if (n < arr[len / 2])
            {
                left = 0;
                right = len / 2 - 1;

                return TestBinarySearch1(n, left, right, arr);
            }
            else
            {
                left = len / 2 - 1;
                return TestBinarySearch1(n, left, right, arr);
            }
        }

        private static int TestBinarySearch1(int n, int left, int right, int[] arr)
        {
            int mid = left + (right - left) / 2;
            if (n == arr[mid])
            {
                return mid;
            }
            else if (n < arr[mid])
            {
                right = mid - 1;
                return TestBinarySearch1(n, left, right, arr);
            }
            else if ((left == right) && n != arr[left])
            {
                return 0;
            }
            else
            {
                left = mid + 1;
                return TestBinarySearch1(n, left, right, arr);
            }
        }

        private static void BinarySearchTreePrograms()
        {
            BinarySearchTree tree = new BinarySearchTree();
            tree.Insert(new NodeBT(3));
            tree.Insert(new NodeBT(4));
            tree.Insert(new NodeBT(1));
            tree.Insert(new NodeBT(6));
            tree.Insert(new NodeBT(5));
            tree.Insert(new NodeBT(9));
            tree.Insert(new NodeBT(7));
            tree.Insert(new NodeBT(2));
            tree.Insert(new NodeBT(8));

            tree.Remove(5); // issues

            tree.Display();

            var res = tree.Search(7);
        }

        private static void WorkWithGraphsAdjacencyList()
        {
            TestQ.Graphs.Graph graph = new TestQ.Graphs.Graph();
            graph.AddNode(new Node1('A'));
            graph.AddNode(new Node1('B'));
            graph.AddNode(new Node1('C'));
            graph.AddNode(new Node1('D'));
            graph.AddNode(new Node1('E'));

            graph.AddEdge(0, 1);
            graph.AddEdge(1, 2);
            graph.AddEdge(2, 3);
            graph.AddEdge(1, 4);
            graph.AddEdge(4, 0);
            graph.AddEdge(2, 4);
            graph.AddEdge(4, 2);

            graph.Print();

            Console.WriteLine(graph.CheckEdge(1, 2)); // B & C - should be true, similar to adjacency matrix 

            Console.WriteLine(graph.CheckEdge(0, 2)); // B & C - should be false,  similar to adjacency matrix 
        }
        // pic attached
        private static void WorkWithGraphsAdjacencyMatrix()
        {
            Graph graph = new Graph(5);
            graph.AddNode(new Node1('A'));
            graph.AddNode(new Node1('B'));
            graph.AddNode(new Node1('C'));
            graph.AddNode(new Node1('D'));
            graph.AddNode(new Node1('E'));

            graph.AddEdge(0, 1);
            graph.AddEdge(1, 2);
            graph.AddEdge(2, 3);
            graph.AddEdge(1, 4);
            graph.AddEdge(4, 0);
            graph.AddEdge(2, 4);
            graph.AddEdge(4, 2);

            graph.Print();

            // graph.depthFirstSearch(4);
            graph.BreadthFirstSearch(4);
        }
        public static void HashTable()
        {
            Hashtable ht = new Hashtable();

            // Adding values
            ht.Add(100, "Bob");
            ht.Add(123, "Patrik");
            ht.Add(321, "Sandy");
            ht.Add(444, "Squid");
            ht.Add(777, "Gary");
        }
        private static void Quick_Sort(int[] arr, int left, int right)
        {
            // Check if there are elements to sort
            if (left < right)
            {
                // Find the pivot index
                int pivot = Partition(arr, left, right);

                // Recursively sort elements on the left and right of the pivot
                if (pivot > 1)
                {
                    Quick_Sort(arr, left, pivot - 1);
                }
                if (pivot + 1 < right)
                {
                    Quick_Sort(arr, pivot + 1, right);
                }
            }
        }
        // Method to partition the array
        private static int Partition(int[] arr, int left, int right)
        {
            // Select the pivot element
            int pivot = arr[left];

            // Continue until left and right pointers meet
            while (true)
            {
                // Move left pointer until a value greater than or equal to pivot is found
                while (arr[left] < pivot)
                {
                    left++;
                }

                // Move right pointer until a value less than or equal to pivot is found
                while (arr[right] > pivot)
                {
                    right--;
                }

                // If left pointer is still smaller than right pointer, swap elements
                if (left < right)
                {
                    if (arr[left] == arr[right]) return right;

                    int temp = arr[left];
                    arr[left] = arr[right];
                    arr[right] = temp;
                }
                else
                {
                    // Return the right pointer indicating the partitioning position
                    return right;
                }
            }
        }

        public static void Merge(int[] left, int[] right, int[] arr)    // not working
        {
            int leftSize = arr.Length / 2;
            int rightSize = arr.Length / 2 - leftSize;
            int i = 0, l = 0, r = 0;

            while (l < leftSize && r < rightSize)
            {
                if (left[l] < right[r])
                {
                    arr[i] = left[l];
                    i++;
                    l++;
                }
                else
                {
                    arr[i] = right[r];
                    i++;
                    r++;
                }
            }

            while (l < leftSize)
            {
                arr[i] = left[l];
                i++;
                l++;
            }
            while (r < rightSize)
            {
                arr[i] = right[r];
                i++;
                r++;
            }
        }

        public static void MergeSort(int[] arr)
        {
            int len = arr.Length;
            int middle = len / 2;

            if (len <= 1) { return; }

            int[] leftArr = new int[middle];
            int[] rightArr = new int[len - middle];

            int i = 0;
            int j = 0;

            for (; i < len; i++)
            {
                if (i < middle)
                {
                    leftArr[i] = arr[i];
                }
                else
                {
                    rightArr[j] = arr[i];
                    j++;
                }
            }

            MergeSort(leftArr);
            MergeSort(rightArr);
            Merge(leftArr, rightArr, arr);
        }

        public static void InsertionSort(int[] arr) // O(n square)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int temp = arr[i];

                for (int j = i; j >= 1; j--)
                {
                    if (arr[j - 1] > arr[j])
                    {
                        arr[j] = arr[j - 1];
                        arr[j - 1] = temp;
                    }
                }
            }
        }

        public static void bubbleSort(int[] input)
        {
            int temp = 0;
            for (int i = 0; i < input.Length - 1; i++)
            {
                for (int j = 0; j < input.Length - 1 - i; j++)
                {
                    if (input[j] > input[j + 1])
                    {
                        temp = input[j];
                        input[j] = input[j + 1];
                        input[j + 1] = temp;
                    }
                }
            }
        }

        public static void selectionSort(int[] arr)
        {
            int temp = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                var lowest = arr[i];
                for (int j = i; j < arr.Length; j++)
                {
                    if (arr[j] < lowest)
                    {
                        lowest = arr[j];
                        temp = j;
                    }
                }
                arr[temp] = arr[i];
                arr[i] = lowest;
            }
        }

        public static int binarySearch(int[] arr, int target)
        {
            int low = 0;
            int high = arr.Length - 1;

            while (high >= low)
            {
                int middle = low + (high - low) / 2;
                if (target == arr[middle])
                {
                    return middle;
                }
                else if (arr[middle] > target)
                {
                    high = middle - 1;
                }
                else
                {
                    low = middle + 1;
                }
            }
            return -1;
        }

        public static void RecMethod(string s, List<string> list)   //india --> i, in, ind, ... n, nd, ndi ... , d, di, ..i,ia, a
        {
            if (s.Length > 0)
            {
                for (int i = 0; i < s.Length; i++)
                {
                    var split = s.Substring(0, i + 1);
                    list.Add(split);
                }
                RecMethod(s.Substring(1), list);
            }
            return;
        }

        static void Print4321Pattern(int input)
        {
            for (int i = input; i > 0; i--)
            {
                for (int j = i; j > 0; j--)
                {
                    Console.Write(j);
                }
                Console.WriteLine("");
            }
        }
        static void Print1234Pattern(int input)
        {
            int c = 1;
            for (int i = 0; i < input; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    Console.Write(c);
                    c++;
                }
                Console.WriteLine("");
            }
        }

        static string RemoveLastComma(string s)
        {
            string res = s;
            if (s[s.Length - 1] == ',')
            {
                res = s.Substring(0, s.Length - 1);
            }
            return res;
        }

        public static async Task<object> RunTasksSync()
        {
            var d = DateTime.Now;

            var task1 = await M1();
            var task2 = await M2();
            var task3 = await M3();

            var d2 = DateTime.Now;

            var diff = d2 - d;

            var data = new
            {
                a = task1,
                b = task2,
                c = task3,
                time = diff,
            };

            Console.WriteLine(data);
            return data;
        }
        public static async Task<object> RunTaskWithErrorHandling()
        {
            var d = DateTime.Now;

            var task1 = M1();
            var task2 = M2();
            var task3 = M3();

            var tasks = new[] { task1, task2, task3 };

            try
            {
                // pass tasks as variable to get all the results in TResult[]
                var allResults = await Task.WhenAll(task1, task2, task3);  // total time now is 2.0012

                var runResult = await Task.WhenAll(tasks);

            }
            catch (Exception ex)
            {
                foreach (var t in tasks)
                {
                    if (t.IsFaulted)
                    {
                        // Log or inspect t.Exception
                    }
                    else if (t.IsCompleted)
                    {
                        // t completed successfully
                    }
                }

                return (500, "One or more tasks failed.");
            }

            // All tasks completed successfully
            var news = await task1;
            var d2 = DateTime.Now;
            var diff = d2 - d;

            var data = new
            {
                taks1 = tasks[0].Status,
                taks2 = task2.Status,
                time = diff
            };
            Console.WriteLine(data);
            return data;
        }
        static async Task Starter()
        {
            await M1();
            await M2();
            Console.Write("c");
        }

        static async Task Finisher()
        {
            await M3();
            await M4();
            Console.Write("d");
        }

        public static async Task<string> M1()
        {
            await Task.Delay(2000);
            return "M1 result";
        }
        public static async Task<string> M2()
        {
            await Task.Delay(2000);
            return "M2 result";
        }
        public static async Task<string> M3()
        {
            await Task.Delay(2000);
            return "M3 result";
        }
        public static async Task M4() { await Task.Delay(2000); }
        public static bool GoodExp(Employee emp)
        {
            return emp.Exp > 5;
        }
        public static bool GoodProjects(Employee emp)
        {
            return emp.Projects > 10;
        }
        public static async void EntryMethod()
        {
            Console.Write("a");
            await Starter();

            Console.Write("b");

            Finisher();

            Console.Write("e");
            //// Create a cancellation token source
            //var cts = new CancellationTokenSource();
            //CancellationToken token = cts.Token;

            //// Start the asynchronous operation
            //Task task = SomeAsyncOperation(token);

            //// Wait for some time
            //await Task.Delay(2000);

            //// Cancel the operation
            //cts.Cancel();

            //try
            //{
            //    // Wait for the task to complete
            //    await task;
            //}
            //catch (OperationCanceledException)
            //{
            //    Console.WriteLine("Operation was canceled before it could be completed.");
            //}
        }

        public static async Task<string> MyAsync()
        {
            Console.WriteLine("start the first method");
            await Starter();
            Console.WriteLine("after starter");

            await Finisher(); ;
            Console.WriteLine("after finisher");
            return "abc";
        }
        public static async Task SomeAsyncOperation(CancellationToken token)
        {
            await Task.Delay(1000, token); // Simulate a long-running operation
            Console.WriteLine("Async operation completed.");
        }
        private static List<string> GetFilteredQueriesPerLanguageMarket1(string[] queries, string market)
        {
            List<string> filteredQueries = new List<string>();

            if (queries == null || queries.Length == 0 || string.IsNullOrEmpty(market))
            {
                return filteredQueries;
            }

            string targetMarket = market.Contains("xx") ? market.Substring(0, market.IndexOf("-")) : market;

            foreach (string query in queries)
            {
                string[] splitQuery = query.Split(';');
                //in case language contains strings like en-*
                if (splitQuery.Length > 1 && splitQuery[1].Contains("*"))
                {
                    splitQuery[1] = splitQuery[1].Substring(0, splitQuery[1].IndexOf("-"));
                }

                if (splitQuery.Length == 2 && splitQuery[1].Trim() == targetMarket)
                {
                    filteredQueries.Add(splitQuery[0]);
                }
            }

            return filteredQueries;
        }

        private static List<string> GetFilteredQueriesPerLanguageMarket(string[] queries, string market)
        {
            List<string> filteredQueries = new List<string>();

            if (queries == null || queries.Length == 0 || string.IsNullOrEmpty(market))
            {
                return filteredQueries;
            }

            string targetMarket = market.Contains("-xx") ? market.Substring(0, market.IndexOf("-")) : market;

            foreach (string query in queries)
            {
                string[] splitQuery = query.Split(';');
                string language = splitQuery[1] ?? "";
                if (splitQuery.Length > 1 && splitQuery[1].Contains("*"))           //Query with ;en-*
                {
                    language = splitQuery[1].Substring(0, splitQuery[1].IndexOf("-"));
                }
                else if (splitQuery.Length == 2 && splitQuery[1].Contains("-xx"))    //Query with ;en-xx
                {
                    language = splitQuery[1].Substring(0, splitQuery[1].IndexOf("-"));
                }
                else if (market.Contains("-xx") && splitQuery[1].IndexOf("-") > 0) // Query with ;en-us and market en-xx
                {
                    language = splitQuery[1].Substring(0, splitQuery[1].IndexOf("-"));
                }

                if (splitQuery.Length == 2 && language.Trim() == targetMarket)
                {
                    filteredQueries.Add(splitQuery[0]);
                }
            }

            return filteredQueries;
        }

        // https://www.youtube.com/watch?v=eQCS_v3bw0Q&list=PLgUwDviBIf0rGlzIn_7rsaR2FQ5e6ZOL9&index=7 // output => [2], [1,1]
        // Finding array with sum == 2
        // image attached for this
        private static void FindSumOfNRecur(int index, List<int> tempArr, List<List<int>> list, int sum, List<int> input)
        {
            if (index >= input.Count)
            {
                if (sum == 2)
                {
                    list.Add(new List<int>(tempArr));
                }
                return;
            }

            sum = sum + input[index];
            tempArr.Add(input[index]);
            FindSumOfNRecur(index + 1, tempArr, list, sum, input);
            tempArr.Remove(input[index]);
            sum = sum - input[index];
            FindSumOfNRecur(index + 1, tempArr, list, sum, input);
        }

        //https://www.youtube.com/watch?v=AxNNVECce8c&list=PLgUwDviBIf0rGlzIn_7rsaR2FQ5e6ZOL9&index=6
        //Recursion on Subsequences | Printing Subsequences // [3,1,2] => 1,2,3,,12,31,312,32
        private static void RecursionTree(List<int> arr, List<int> temp, int index, int n, List<List<int>> list)
        {
            //  var res = new List<List<int>>();
            if (index >= n)
            {
                list.Add(new List<int>(temp));
                Console.WriteLine(temp);
                return;
            }

            temp.Add(arr[index]);
            RecursionTree(arr, temp, index + 1, n, list);
            temp.Remove(arr[index]);
            RecursionTree(arr, temp, index + 1, n, list);
        }

        private static int[] ReverseArrayRecur(int[] arr, int index, int temp)
        {
            if (index >= arr.Length / 2)
            {
                return arr;
            }

            temp = arr[index];

            arr[index] = arr[arr.Length - index - 1];
            ReverseArrayRecur(arr, index + 1, temp);
            arr[arr.Length - index - 1] = temp;
            return arr;
        }

        private static int Fibonacci(int n)
        {
            if (n <= 1)
            {
                return n;
            }

            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }

        private static int sumOfNIntRecur(int n)
        {
            if (n == 0)
            {
                return 0;
            }
            else
            {
                return sumOfNIntRecur(n - 1) + n;
            }
        }

        private static void PrintNameNTimes(string name, int n)
        {
            if (n == 0) { return; }
            Console.WriteLine(name);
            PrintNameNTimes(name, n - 1);
        }

        //https://www.youtube.com/watch?v=f2ic2Rsc9pU&t=907s
        private static void recurPurmutate(int index, List<List<int>> res, int[] arr) //[1,2,3] -->  [1,2,3], [1,3,2], [2,1,3], [2,3,2] , [3,1,2], [3,2,1]
        {
            if (index == arr.Length)
            {
                res.Add(arr.ToList());
                index = 0;
                return;
            }
            for (int i = index; i < arr.Length; i++)
            {
                Swap(i, index, arr);
                recurPurmutate(index + 1, res, arr);
                Swap(i, index, arr);
            }
        }
        private static void Swap(int i, int j, int[] arr)
        {
            var temp = arr[i]; arr[i] = arr[j]; arr[j] = temp;
        }
        //https://www.youtube.com/watch?v=f2ic2Rsc9pU&t=907s
        public static List<List<int>> permutate(int[] arr) // arr = [1,2,3] -->  [1,2,3], [1,3,2], [2,1,3], [2,3,2] , [3,1,2], [3,2,1]
        {
            int index = 0;
            var res = new List<List<int>>();
            recurPurmutate(index, res, arr);
            return res;
        }
        public static void checkDefault(int? xxx = 1)
        {
            var test = xxx;
            Console.Write(xxx);
        }
        private static bool isAllFriend(int[] arr)
        {
            var obj = new QuickUnionUF(arr);
            bool res = true;
            for (int i = 0; i < arr.Length - 1; i++)
            {
                while (obj.root(arr[i]) != obj.root(arr[i + 1]))
                {
                    res = false;
                    break;
                }
            }
            return res;
        }
        private static int GCD(int m, int n)
        {
            if (m % n == 0) return n;
            return GCD(n, m % n);
        }
        private static int BinarySearch1(int left, int right, int[] data, int v)
        {
            // var data = new int[] { 1, 3, 4, 5, 6, 7, 8, 9, 11 };
            if (right - left <= 0) return -1;
            int mid = (left + right) / 2;

            if (data[mid] == v) { return mid; }

            if (data[mid] > v) { right = mid - 1; }
            if (data[mid] < v)
            {
                left = mid + 1;
            }


            return BinarySearch1(left, right, data, v);

        }
        private static int BinarySearch(int left, int right, int[] data, int v)
        {
            // var data = new int[] { 1, 3, 4, 5, 6, 7, 8, 9, 11 };

            int midIndex = (left + right) / 2;
            int mid = data[midIndex];
            if (((left == right) || (left + 1 == right)) && (mid != v))
            {
                return -1;
            }
            if (mid > v)
            {
                right = midIndex;
                return BinarySearch(left, right - 1, data, v);
            }
            if (mid < v)
            {
                left = midIndex;
                return BinarySearch(left + 1, right, data, v);
            }
            if (mid == v)
            {
                return midIndex;
            }

            return -1;
        }
        public static int fib(int n)
        {
            if (n == 0) return 0;
            if (n == 1) return 1;
            return fib(n - 1) + fib(n - 2);
        }
        public static string BinaryConverter(int n)
        {
            string s = "";
            if (n <= 1)
            {
                return "1";
            }
            return BinaryConverter(n / 2) + (n % 2).ToString();
        }
        private static void LinkedListOps()
        {
            LinkedList list = new LinkedList();

            Node top = new Node(1);
            list.addToEnd(top, new Node(2));
            list.addToEnd(top, new Node(3));
            list.addToEnd(top, new Node(4));
            //list.addToEnd(top, new Node(5));

            printList(top);

            top = reverseLinkedList(top);

            printList(top);
        }
        public static Node reverseLinkedList(Node head)
        {
            if (head == null || head.next == null)
            {
                return head;
            }

            Node newHead = reverseLinkedList(head.next);
            Node newNode = head.next;
            newNode.next = head;
            head.next = null;
            return newHead;

        }
        public static void printList(Node top)
        {
            while (top != null)
            {
                Console.WriteLine(top.value);
                top = top.next;
            }
        }
        public static async Task method1()
        {
            Console.WriteLine("task start");
            await method2();
            Console.WriteLine("task completed");
        }
        public static async Task method2()
        {
            Console.WriteLine("method2 start");
            await Task.Delay(5000);
            Console.WriteLine("method2 end");

        }
        internal static void RotateLeft()
        {
            int[] array = new int[5] { 1, 2, 3, 4, 5 };
            int size = array.Length;
            int temp;


            for (int i = 0; i < size - 1; i++)
            {
                temp = array[i + 1];
                array[i + 1] = array[i];
                array[i] = temp;
            }

            //for (int j = size - 1; j > 0; j--)
            //{
            //    temp = array[size - 1];
            //    array[array.Length - 1] = array[j - 1];
            //    array[j - 1] = temp;
            //}

            foreach (int num in array)
            {
                Console.Write(num + " ");
            }
        }

        //int ticket1 = TicketCounter.GiveTicket();
        //int ticket2 = TicketCounter.GiveTicket();
        //int ticket3 = TicketCounter.GiveTicket();

        //static bool checkedAdjecent = false;
        //static int rowChecked = 0;
        //static int colChecked = 0;
        //static bool moveLeft = false;
        static bool[,] grid = new bool[10, 8]
                {
                   { true, true,  false, false,  false,  false,true,false },
                   { false, true, true,   false,  false,  false,true,true },
                   { false, false, true,  true,   false,  false,false,true  },
                   { false, true,  true,  true,   false,  false,true,true },
                   { true,  false,  false, false,  true ,  false, true,false  },
                   { false, true, false, false,  true  , true,true,false },
                   { true,  true, false,   true,  true  , true,true,false },
                   { true,  true, false,  false,  true  , false,true,false },
                   { true, true, false,   false,  true  , false,true,true },
                   { false, false, false,  true,  false , false,false,true }
                };
        public static bool isPercolates()
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);

            bool[,] visited = new bool[10, 8];

            for (int col = 0; col < cols; col++)
            {
                if (grid[0, col] && !visited[0, col])
                {
                    if (DFS(0, col, rows, cols, visited))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool DFS(int row, int col, int rows, int cols, bool[,] visited)
        {
            if (row == rows - 1)
            {
                return true;
            }
            if (grid[row, col])
            {
                visited[row, col] = true;
            }

            int[] dr = { -1, 0, 1, 0 };
            int[] dc = { 0, 1, 0, -1 };

            for (int i = 0; i < 4; i++)
            {
                int newRow = row + dr[i];
                int newCol = col + dc[i];

                if (newRow < rows && newCol < cols && col < cols && row < rows && newRow >= 0 && newCol >= 0 &&
                    grid[newRow, newCol] && !visited[newRow, newCol])
                {
                    return DFS(newRow, newCol, rows, cols, visited);
                }
            }
            return false;
        }

        static int[,] grid1 = {
            {1, 1, 0, 1, 0},
            {1, 0, 1, 1, 1},
            {1, 1, 1, 1, 1},
            {0, 0, 0, 1, 1}
        };
        public static void makeMatrixCrossed()
        {
            var rows = new int[4];
            var cols = new int[5];
            for (int i = 0; i < grid1.GetLength(0); i++)
            {
                for (int j = 0; j < grid1.GetLength(1); j++)
                {
                    if (grid1[i, j] == 0)
                    {
                        rows[i] = 1;
                        cols[j] = 1;
                    }
                }
            }

            makeZero(rows, cols);
        }
        public static void makeZero(int[] rows, int[] cols)
        {
            for (int i = 0; i < grid1.GetLength(0); i++)
            {
                for (int j = 0; j < grid1.GetLength(1); j++)
                {
                    if ((rows[i] == 1 || cols[j] == 1))
                    {
                        grid1[i, j] = 0;
                    }
                }
            }
        }
        public static void printPascalTriangle(int n)
        {
            n = 7;
            var arr = new int[n, n];
            arr[0, 0] = 1;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    if (j > 0 && i > 0)
                    {
                        arr[i, j] = arr[i - 1, j - 1] + arr[i - 1, j];
                    }
                    else
                    {
                        arr[i, j] = 1;
                    }
                    Console.Write(arr[i, j]);
                    Console.Write(" ");
                }
                Console.WriteLine();
            }
        }
        public static void permutaion()
        {
            //            Problem statement
            //You are given an array ‘a’ of ‘n’ integers.
            //You have to return the lexicographically next to greater permutation.
            //Note:
            //If such a sequence is impossible, it must be rearranged in the lowest possible order.
            //Example:
            //        Input: 'a' = [1, 3, 2]
            //Output: 2 1 3
            //Explanation: All the permutations of[1, 2, 3] are[[1, 2, 3], [1, 3, 2], [2, 1, 3], [2, 3, 1], [3, 1, 2], [3, 2, 1], ].Hence the next greater permutation of[1, 3, 2] is [2, 1, 3].

            int[] arr = new int[] { 2, 5, 4, 3, 1 }; // --> 1432, 1234

            for (int i = arr.Length - 1 - 1; i >= 0; i--)
            {
                var smallest = arr[i + 1];
                if ((smallest > arr[i]))
                {
                    var temp = arr[i];
                    arr[i] = arr[arr.Length - 1];
                    arr[arr.Length - 1] = temp;

                    var restArray = new int[arr.Length - i - 1];
                    if (restArray.Length > 1)
                    {
                        for (int j = 0; j < restArray.Length; j++)
                        {
                            restArray[j] = arr[j + i + 1];
                        }

                        sortArray(restArray);

                        for (int j = 0; j < restArray.Length; j++)
                        {
                            arr[j + i + 1] = restArray[j];
                        }
                    }
                    break;
                }
            }
            for (int j = 0; j < arr.Length; j++)
            {
                Console.Write(arr[j] + " ");
            }
        }
        public static void sortArray(int[] arr)
        {
            // int[] arr = new int[] {4,2,1,5,3 };
            int t = 0;
            for (int i = 0; i < arr.GetLength(0) - 1; i++)
            {
                for (int j = 0; j < arr.GetLength(0) - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        t = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = t;
                    }
                }
            }

            Console.Write(arr);
        }

        // 1,2,3,4  --> output 2,3,4,1 ; 3,4,1,2 ; 4,1,2,3
        public void numberRoud()
        {
            var arr = new int[] { 1, 4, 3, 2 };
            sortArray(arr);
            var sorted = new int[6, arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                sorted[0, i] = arr[i];
            }
            for (int i = 1; i < sorted.GetLength(0); i++)
            {
                int lowest = sorted[i - 1, 0];
                for (int j = 0; j < arr.Length - 1; j++)
                {
                    int temp = arr[0];
                    sorted[i, j] = sorted[i - 1, j + 1];
                    if (j + 2 == arr.Length)
                    {
                        sorted[i, j + 1] = lowest;
                    }
                }
            }
        }

    }
}
