using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using TestQ;
using TestQ.Graphs;
using static LinkedList;


namespace TestQ
{
    public class GrandParent
    {
        public void Print() => Console.WriteLine("GrandParent");
    }
    public class Parent : GrandParent
    {
        public virtual void Print() => Console.WriteLine("Parent");
    }

    public class Child : Parent
    {
        public override void Print() => Console.WriteLine("Child");
    }

    public class SuperChild : Child
    {
        public void Print() => Console.WriteLine("Super Child");
    }

    public sealed class SuperNormalChild : Child
    {
        public new void Print() => Console.WriteLine("Super normal Child");
    }

    public class Counter
    {
        private int count;
        public void Increase() => count++;
    }

    class MyService
    {
        public MyService(string x) { 
            Console.WriteLine("string"); }
        public MyService(object x) {
            Console.WriteLine("object"); }
    }

    class Program
    {
        public Func<Employee, bool> isPro;  // this can also    be used
        delegate bool IsPromotable(Employee emp);
        public static void PromoteEmployee(IList<Employee> employeeList, Func<Employee, bool> isEligibleToPromote)
        {
            foreach (Employee emp in employeeList)
            {

                if (isEligibleToPromote(emp))
                {
                    Console.WriteLine(emp.Name + " Promoted");
                }
            }
        }
        static bool m1(int i)
        {
            return i > 3;
        }
        static async Task<int> RunFirstAsyncAwaitTask()
        {
            await Task.Delay(3000);
            Console.WriteLine("First Task completed");
            return 3;
        }
        static async Task<int> RunSecondAsyncAwaitTask1()
        {
            await Task.Delay(4000);
            Console.WriteLine("Second Task completed");
            return 4;
        }
            
        static async Task Main(string[] args)
        {
            MyClass m = new MyClass();
            m.Show();

            IFirst i1 = new MyClass();
            i1.Show();

            Program1 p1 = new Program1();
            var res1 = p1.m1(5);
            
            string o = "1";
            Console.WriteLine("start");

            var t11 = Test1.GetInstance();

            var value1 = SingleTon_config.Instance(27).BaseNumber;
            var value2 = SingleTon_config.Instance(28).BaseNumber;
            var value3 = SingleTon_config.Instance(0).ConfigDetails.Value;

            // Tree with node

            var res = Task.WhenAny(RunFirstAsyncAwaitTask(), RunSecondAsyncAwaitTask1()); //  it returns Task<Task<int>> so we need to use .Result.Result
            int value = res.Result.Result;
            Console.WriteLine("RunFirstAsyncAwaitTask output " + value);

            var resWhenAll = Task.WhenAll(RunFirstAsyncAwaitTask(), RunSecondAsyncAwaitTask1());
            Console.WriteLine("RunFirstAsyncAwaitTask WhenAll output " + string.Join(", ",  resWhenAll.Result));    // using Task.WhenAll we get T[] as output

            var t1 = Task.Delay(1000).ContinueWith(_ => "First");
            var t2 = Task.Delay(2000).ContinueWith(_ => "Second");
            var whenAllRes = await Task.WhenAll(t1, t2);   
            Console.WriteLine(string.Join("ContinueWith whenAllRes, ", whenAllRes));     // it uses await so we dont need to use .Result.Result, we need only .Result

            var whenAnyRes = await Task.WhenAny(t1, t2);    // it uses await so we dont need to use .Result.Result, we need only .Result
            Console.WriteLine("ContinueWith whenAnyRes " + whenAnyRes.Result);

            async Task Task1()
            {
                await Task.Delay(2000);   // simulate work
                Console.WriteLine("Task 1 done after 2s");
            }

            Task1();
            Task.Run(() =>
            {
                Thread.Sleep(1500);
                Console.WriteLine("Work finished");
            });

            Console.WriteLine("Main thread waited asynchronously");

            Console.WriteLine(o);
           // CharGrouping();
            if (true)
            {
                //IA x = new Test();
                //    x.Hello();
                //    IB y = new Test();
                //    y.Hello();
                //    var xy = new Test();
                //    ((IB)xy).Hello();;
            }          
            Console.WriteLine("ok");

            #region calling methods
            //  var x = await RunTaskWithErrorHandling();

            //  TestAB.main(["1"]);

            // var res = Get6174(1111, 0);
            //var list = new List<int> { 1, 2, 4, 5, 6, 7 };
            //ConsumeYield(list);            //TestLSPError.test();

            // Unboxing
            //Int32 a = 64;
            //object b = a;
            //long l = (long)b;

            //// Hashset
            //int[] numbers = { 9, 3, 5, 1, 4, 2, 5, 6 };
            //var seen = new HashSet<int>();

            //foreach (var num in numbers)
            //{
            //    if (!seen.Add(num))
            //    {
            //        Console.WriteLine($"number is : {num}");
            //    }
            //}

            //// Func Actions
            //var actions = new List<Action>();

            //for (int i = 0; i < 3; i++)
            //{
            //    actions.Add(() => Console.WriteLine(i));
            //}

            //foreach (var action in actions)
            //{
            //    action();
            //}
            //Console.WriteLine("");

            //// Multicast delegate
            //Func<int> f1 = () => 1;

            //Func<int> f2 = () => 2;

            //var f = f1 + f2;

            //Console.WriteLine(f());     // 2  // last output considered


            //var reversedSentence = reverseSentence("abcvba a bcd efg");
            //reverseEachword("abcd");
            // addition / dictionay problem
            // var res = addition2([2, 7, 11, 15], 26);

            // test Liskov substitution
            //TestLSPSuccess.Test();

            // check if string is more of the object type
            //MyService service = new MyService(null);

            //MyService service1 = new MyService((object)null);


            // check if same object
            //var c1 = new Counter();
            //var c2 = c1;
            //c2.Increase();
            //Console.WriteLine(c1 == c2);        // value ?

            // check polymorphism virual and override
            //GrandParent gp = new GrandParent();
            //Parent p = new Parent();
            //Child ch = new Child();
            //GrandParent gc = new GrandParent();
            //SuperChild super = new SuperChild();

            //gc.Print();     // Grand parent as its not virtual
            //gp = new Parent();
            //gp.Print();     //GrandParent , Parent
            //gp = new Child();
            //gp.Print();     // Grandarent, Child
            //p = new Child();
            //p.Print();      // Child, Child

            //ch = new SuperChild();
            //ch.Print();		// Child, Child

            ////Console.WriteLine(res);

            //Parent pc = new Child();
            //pc.Print();
            //Parent ps = new SuperChild();
            //ps.Print();

            //Parent p2 = new SuperNormalChild();
            //p2.Print();

            SuperNormalChild snc = new SuperNormalChild();
            snc.Print();

            //virtual override
            //TestAnimal testDog = new TestDog();
            //var res = testDog.Eat();

            // on await, task, .Result
            //Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Main method started on Thread ID: {Thread.CurrentThread.ManagedThreadId}");

            //Console.WriteLine("\n--- Scenario 1: Using await ---");
            //// We await the result of RunAsyncOperation.
            //// The Main method itself is async.
            //// This is the correct way to consume the Task from an async Main.
            //Task asyncTask = RunAsyncOperation();

            //// While RunAsyncOperation is awaiting its Task.Delay,
            //// the Main method can continue briefly before awaiting asyncTask.
            //// Or, if there was no 'await asyncTask' here, Main would exit,
            //// and the async operation would continue in the background.
            //Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Main method: I'm free to do other things while AsyncOp runs... (1) on Thread ID: {Thread.CurrentThread.ManagedThreadId}");
            //// Simulate a tiny bit more synchronous work on Main thread
            //Thread.Sleep(500);
            //Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Main method: Still free... (2)  on Thread ID: {Thread.CurrentThread.ManagedThreadId}");

            //// Now, Main *awaits* for RunAsyncOperation to complete.
            //// This is where Main method pauses, but *doesn't block*.
            //// It simply registers a continuation and returns control to the .NET runtime.
            //// The application's main thread is then available until asyncTask completes.
            //await asyncTask;
            //Console.WriteLine(SynchronizationContext.Current == null ? "No synchronization context" : "Synchronization context present");
            //Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Main method: AsyncOp finished. (3)  on Thread ID: {Thread.CurrentThread.ManagedThreadId}");


            //Console.WriteLine("\n--- Scenario 2: Using .Result (Blocking) ---");
            //Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Main method: About to call RunBlockingOperation.");
            //RunBlockingOperation(); // This call will block Main thread for 2 seconds
            //Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Main method: RunBlockingOperation finished. (4)  on Thread ID: {Thread.CurrentThread.ManagedThreadId}");

            //Console.WriteLine($"\n[{DateTime.Now:HH:mm:ss.fff}] Main method finished on Thread ID: {Thread.CurrentThread.ManagedThreadId}");


            //MyAsync().GetAwaiter().GetResult();
            //Console.WriteLine(sumOfNIntRecur(4));
            // int[] arr = { 6,1,7,4,2, 3, -1, 5 };

            // BinarySearchTreePrograms();

            //var arr = new int[] { 1, 3, 4, 5, 6, 7, 8, 9, 11 };

            //var res = BinarySearchTree3(arr, 1);
            //Console.WriteLine(res);
            //Console.WriteLine(TestBinarySearch(7, arr));
            //Console.WriteLine(TestBinarySearch(5, arr));
            //Console.WriteLine(TestBinarySearch(2, arr));    

            //WorkWithGraphsAdjacencyMatrix();
            // WorkWithGraphsAdjacencyMatrix();

            // Quick_Sort(arr, 0, arr.Length -1);
            //for (int j = 0; j < arr.Length; j++)
            //{
            //    Console.WriteLine(arr[j]);
            //}

            //CustomList<int> list1 = new CustomList<int>();
            //var arr = new[] { 1, 2, 3, 4, 5 };
            //var res = CustomList<int>.FilterItem(arr, m1);

            //Task.Run(() => EntryMethod());
            //EntryMethod();

            //var arr = new List<int> { 1, 2, 1 };
            //var res = new List<List<int>>();
            //var tempArr = new List<int>();
            //FindSumOfNRecur(0, tempArr, res, 0, arr);

            //var arr = new List<int> { 3, 1, 2 };
            //var res = new List<List<int>>();
            //RecursionTree(arr, new List<int>(), 0, arr.Count, res);
            //---------
            //  var res = Fibonacci(5);
            //---------

            //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8 };
            //var res = ReverseArrayRecur(arr, 0, arr[0]);
            //---------

            //  int res = sumOfNIntRecur(6);
            //---------

            //PrintNameNTimes("Alex", 4);
            //---------

            //var res = new List<int>();
            //int[] arr = { 20, 40, 50, 10, 32, 7, 22, 12, 3, 0, 6, -1, -2 }; //{6, 7, 2 , 1};  //
            ////  LeadersInArray(arr, 0, res, arr[0]);
            //var leaders = LeadersInArray2(arr);

            // var arr = new[] { 1, 2, 3 };
            // permutate(arr); // correct permutation
            // old permutaion();

            // checkDefault(null);

            // makeMatrixCrossed();

            //var data = new int[] { 2,2,4,5,4,4,4,1,1 }; // data for isAllFriend func
            //var res = isAllFriend(data);

            //var res = isPercolates();

            // var xx = BinarySearch1(0,data.Length, data, 9);
            //var perms = new Permutations<char>("abc");
            //perms.Generate();

            //var xx = Binary(0, data.Length, data, 9);
            // var xx = GCD(72, 60);

            // Console.WriteLine(res);
            #endregion

            Console.ReadLine();
        }

        public static void RecursiveTreePrint(Tree[] children, string space)
        {
            if(children == null) { return; }
            space = space + "       ";

            foreach (var child in children)
            {
                Console.WriteLine(space + child.Name);
                RecursiveTreePrint(child.ChildTree, space);
            }
        }

        public  static void FindMatchAddToTarget()
        {
            // 👉 Find two numbers in the array that add up to a given target.   target --> 5
            int target = 5;
            var d = new Dictionary<int, int>();
            var arr = new int[] { 12, 4, 4, 4, 43, 2, 2 };
            foreach (int i in arr)
            {
                //int num = arr[i];
                int complement = target - i;

                if (d.ContainsKey(complement))
                {
                    Console.WriteLine($"Pair found: {i}, {d.First(x => x.Value == i).Key}");
                }
                else if (!d.ContainsKey(i))  // avoid duplicates
                {
                    d[i] = complement;
                }
            }
        }
        public static async Task RunTaskInParallel()
        {
            var t1 = Task.Delay(2000).ContinueWith(_ => Console.WriteLine("Task 1 done after 2s"));
            var t2 = Task.Delay(5000).ContinueWith(_ => Console.WriteLine("Task 2 done after 5s"));
            var t3 = Task.Run(() => Console.WriteLine("Task 3 started immediately"));

            await Task.WhenAll(t1, t2, t3);

            Console.WriteLine("All tasks are done");
        }

        public static int GetFirstUniquesLetter()
        {
            var s = "swisews";
            bool b = true;
            char c = s[0];
            for (int i = 0; i < s.Length; i++)
            {
                c = s[i];
                b = true;
                for (int j = i + 1; j < s.Length; j++)
                {
                    if (c == s[j])
                    {
                        b = false;
                        break;
                    }
                }

                if (b)
                {
                    break;
                }
            }

            return c;
        }

        // select the sub array on summing up we get max value, output the max value
        public static int GetMaxSumBySubArray()
        {
            int[] arr = [1, -2, 4, 3, -5, 3, 2, -1, 2, -3, -9, 5, 0, -1, -8, 7, 5, -1, 3,-3];   // 7,5,-1,3 --> 14

            var max = arr[0];
            var cmax = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                var arri = arr[i];
                cmax = Math.Max(arri, cmax + arri);
                max = Math.Max(max, cmax);
            }

            return max;
        }

        // size of the largest array whose numbers are increasing from left to right
        public static int GetLargestIncreasingSubArraySize()
        {
            int[] arr = [1,2,4,3, 5, 3, 2, -1, 2, 3, 4,5,0,-1,2,3,4, 1];    //  -1, 2, 3, 4,5 --> 5 

            int cmax = 0; int count = 1;

            for (int i = 0; i < arr.Length - 1; i++)
            {
                if (arr[i + 1] > arr[i])
                {
                    count++;
                }
                else
                {
                    count = 1;
                }

                cmax = Math.Max(cmax, count);
            }

            return cmax;
        }

        //
        public static void RemoveDuplicateFromList1()
        {
            var arr = new int[] { 1, 4, 4, 4, 4, 3, 43, 4, 54, 4, 8, 6, 4,7 };
            int max = arr[0];
            int c = 1;

            for (int i = 1; i < arr.Length; i++)
            {
                var item = arr[i];
                if (item == max)
                {
                    c++;
                }
                else
                {
                    c--;
                }
                if(c <= 0)
                {
                    max = arr[i];
                    c = 1;
                }
            }


            for (int i = 0;i < c; i++)
            {
                Console.WriteLine(arr[i]);
            }
        }
 
        public static List<int> sortAndPutZerosAtEnd()
        {
            int[] arr = new int[] { 9, 3, 5, 2, 5, 0, 4, 0, 1, -1, 4 };
            int zero = 0;
            var o = new List<int>();
            var l = new List<int>();
            foreach (var x in arr)
            {
                if(x == 0)
                {
                    o.Add(x);
                }
                else
                {
                    l.Add(x);
                }
            }

            l.Sort();

            l.AddRange(o);
            return l;

        }

        // Find shorted distance between a driver(int) and numbers in array(wifi)
        // if two distance is same then return shorter number
        public static int LeastDistanceWifiProblem()
        {
            int[] arr = [6, 2, 7, 0, 4, 9]; //for 6, 2, 7, 0, 4, 9 output --> 4
            int driver = 5;
            int position = arr[0];
            int diff = Math.Abs(arr[0] - driver);
            int min = diff;
            foreach(var item in arr)
            {
                diff = Math.Abs(item - driver);
                if(diff == min)
                {
                    position = item < position ? item : position;
                }
                if(diff < min)
                {
                    min = diff;
                    position = item;
                }
            }

            return position;
        }

        // Find distinct without inbuilt method.
        public static void FindDistinct()
        {
            int[] arr = [5, 2, 2, 4, 1, 3, 2, 7, 4];

            // if array is sorted

            //Array.Sort(arr);
            //int n = arr.Length;
            //int uniqueCount = 0;
            //for (int i = 0; i < n; i++)
            //{
            //    var current = arr[i];
            //    if (i == 0 || current != arr[i - 1])
            //    {
            //        if (i > 1)
            //        { var prev = arr[i - 1]; }
            //        arr[uniqueCount] = current;
            //        uniqueCount++;
            //    }
            //}

            //Console.WriteLine("Sorted array without duplicates:");
            //for (int i = 0; i < uniqueCount; i++)
            //{
            //    Console.Write(arr[i] + " ");
            //}

            // if array is not sorted

            int l = arr.Length;

            int c = 0;
            for (int i = 0; i < l; i++)
            {
                var el = arr[i];
                bool isDuplicate = false;

                for (int j =0; j < c; j++)
                {
                    var ej = arr[j];
                    if (el == ej)
                    {
                        isDuplicate = true;
                        break;
                    }
                }

                if (!isDuplicate)
                {
                    arr[c] = el;
                    c++;
                }
            }
           
            for (int i = 0; i < c; i++)
            {
                 Console.WriteLine(arr[i]);
            }
        }

        public static void DecimalString()
        {
            double[] arr = [2, 3, -1, -2, 0, 4];
            double p = 0; long n = 0; long z = 0;
            foreach (var xx in arr)
            {
                if (xx > 0)
                {
                    p++;
                }
                else if (xx < 0)
                {
                    n++;
                }
                else
                {
                    z++;
                }
            }

            double c = arr.Length;
            double b = (double)p / (double)c;
            Console.WriteLine(b.ToString("F6"));    // 0.111000 6 digits after .
            b = n / c;
            Console.WriteLine(b.ToString("F6"));
            b = z / c;

            Console.WriteLine(b.ToString("F6"));
        }
        public static List<string> GetSortedByLengthAndString()
        {
            var s = new string[] { "ankit", "suraj", "xyz", "abc", "de" };  // output --> de, abc, xyz, ankit, suraj

            var sorted = s
                .OrderBy(x => x.Length)      // First by length
                .ThenBy(x => x)              // Then alphabetically
                .ToList();

            var first = s.ToList();
            first.Sort();
            var sec = first.OrderBy(x => x.Length).ToList();
            return sec;
        }
        public static IEnumerable<int> IntersectInHashset()
        {
            var setA = new int[] { 1, 2, 3 };
            var setB = new int[] { 1, 2, 3, 4, 5 };

            var res = setA.Intersect(setB);

            Console.WriteLine(res);
            return res;
        }
        public static string GetMoreThanOneCountCharsUsingHashSet()
        {
            string s = "bbccfgaaavvx";    // abcv        // find unique, sorted elements having count > 1
            //string s = "baasddsdsdvxxcxcxvvzmbbc";

            var seen = new HashSet<char>();
            var final = new HashSet<char>();

            foreach (var c in s)
            {
                if(!seen.Add(c))
                {
                    final.Add(c);
                }
            }

            var a = final.ToArray();
            Array.Sort(a);

            var res =  new string(a);
            return res;
        }
        public static string GetMoreThanOneCountChars()
        {
            //string s = "bbccfgaaavv"    // abcv
            string s = "baasddsdsdvxxcxcxvvzmbbc";  
            string res = "";
            var d = new Dictionary<char, int>();      // SortedDictionary already sorted

            foreach (char c in s)
            {
                if (!d.ContainsKey(c))
                {
                    d.Add(c, 1);
                }
                else
                {
                    d[c]++;
                }
            }

            foreach(var key in d.Keys)
            {
                if (d[key] > 1)
                {
                    res = res + key;
                }
            }

            // using Linq --> String.Concat((input.orderby(x => x)); 
            var sorted1 = string.Concat(res.OrderBy(x => x));

            // using Array.Sort()
            char[] chars = res.ToCharArray();
            Array.Sort(chars);
            string sorted = new string(chars);

            var cr = res.ToCharArray();
            Array.Sort(cr);
            res = new string(cr);

            return res;
        }
        public static int MaxCountWithoutDict()     // find if any element occourred more than half the count times
        {
          // var arr = new int[] { 4, 4, 3, 2, 4 };  //4 as 4 occours more than half length of the arr
           // var arr = new int[] { 4, 3, 4 };  //4 as 4 occours more than half length of the arr
            var arr = new int[]  {1, 8, 4, 4, 4, 3, 43, 4, 54, 4, 8, 6, 7 }; //{ 2, 5, 4, 5, 5,  5, 5, 4, 4 }; // 5

            int candidate = -1;
            int count = 0;

            // Phase 1: Find a potential candidate
            foreach (var num in arr)
            {
                if (count == 0)
                {
                    candidate = num;
                    count = 1;
                }
                else if (candidate == num)
                {
                    count++;
                }
                else
                {
                    count--;
                }
            }

            // Phase 2: Confirm candidate appears more than n/2 times
            int finalCount = 0;
            foreach (var num in arr)
            {
                if (num == candidate)
                    finalCount++;
            }

            if (finalCount > arr.Length / 2)
                return candidate;
            else
                return -1; // No majority element
        }

        //using hashset
        public static void RemoveDuplicateFromList()
        {
            var arr = new int[] { 1, 2, 3, 2, 4, 5 };
            var list = arr.ToList();

            var h = new HashSet<int>();
            foreach(var a in list)
            {
                if (!h.Add(a))
                {
                    list.Remove(a);
                }
            }

            var aa = list.ToArray();
        }  
        public static int MinSwapsToBalance()
        {
            string s = "(()))())(";
            int balance = 0, mismatch = 0;

            foreach (char ch in s)
            {
                if (ch == '(')
                    balance++;
                else // ch == ')'
                {
                    balance--;
                    if (balance < 0)
                    {
                        mismatch++;
                        balance = 0;
                    }
                }
            }

            var res = (mismatch + 1) / 2;
            return res;
        }

        public static string CharAndCountFromString()   //a3b2c3d2e3
        {
            var s = "aaabbccccddeee";

            var res = from c in s
                      group c by c into g
                      select new
                      {
                          c = g.Key,
                          count = g.Count()
                      };

            return "a";
        }

        public static int GetMaxNumFromString()
        {
            var s = "dsd234dsd4567cdc4598ds1298";   // max num inside - 4598
            var max = 0;
            int hold = 0;
            foreach (var c in s)
            {
                if(int.TryParse(c.ToString(), out int n))
                {
                    hold = (hold * 10) + n;
                    max = max > hold ? max : hold; 
                }
                else
                {
                    hold = 0;
                }
            }

            return max;
        }

        public static int Get6174(int num, int count)   //Kaprekar's constant 
        {
            int c = count + 1;
            var sort = num;
            var digits = num.ToString().ToCharArray().ToList();
            digits.Sort();

            var asc = int.Parse(string.Join("", digits));

            // Descending sort
            digits.Reverse();
            var desc = int.Parse(string.Join("", digits));

            var diff = desc - asc;

            if (diff == 6174)
            {
                return c;
            }
            else if(diff  == 0)
            {
                return 0;
            }
            else
                return Get6174(diff, c);
             
        }

        public static void ConsumeYield(List<int> list)
        {
            foreach(var x in GetEven(list))
            {
                Console.WriteLine(x);
            }
        }

        public static IEnumerable<int> GetEven(List<int> list)
        {
            foreach(var x in list)
            {
                if(x % 2 == 0)
                {
                    yield return x;
                }
            }
        }

        //12321
        public static bool palindromeCheck(string str)  // 1224221 --> true
        {
            for (int i = 0; i < str.Length / 2; i++)
            {
                if (str[i] != str[str.Length -i - 1])
                {
                    return false;
                }
            }
            return true;
        }

        public static string reverseSentence(string str)
        {
            str = "Welcome to Csharp corner";
            string[] arr = str.Split(' ');
            var o = new string[arr.Length];

            for (int i = arr.Length-1; i >= 0; i--)
            {
                o[arr.Length - i -1] = arr[i];
            }

            string res = "";

            foreach(var x in o)
            {
                res = res + x + " ";
            }

            return res.Trim();
        }

        public static string reverseEachword(string s1)
        {
            var s = "hello world";
            var o = s.Reverse().ToArray();
            var res = new string(o);
            return res;
        }

        // Given an array of integers nums and an integer target, return indices of the two numbers such that they add up to the target.
        //  Explanation: nums[0] + nums[1] = 2 + 7 = 9
        // Input: nums = [2, 7, 11, 15], target = 9  
        public static int[] addition(int[] arr, int target)
        {
            int left = target;
            int[] output = new int[2];
            for (var i = 0; i < arr.Length; i++)
            {
                output[0] = arr[i];
                left = target - arr[i];

                for( var j = i + 1; j < arr.Length; j++)
                {
                    if(left - arr[j] == 0)
                    {
                        output[1] = arr[j];
                        left = 0;
                        break;
                    }
                }

                if(left == 0)
                {
                    break;
                }
            }
            return output;
        }


        public static int[] addition2(int[] arr, int target)
        {
            int left = target;
            int[] output = new int[2];

            var dict = new Dictionary<int, int>();
            for(int i = 0; i < arr.Length;i++)
            {
                output[0] = arr[i]; 
                left = target - arr[i];
                if (dict.ContainsKey(left))
                {
                    output[1] = left;
                    break;
                }
                dict.Add(arr[i], left);
            }
            
            return output;
        }

        public static string reverseStr(string str)
        {
            var ch = new Char[str.Length];
            for(int i =0, j = str.Length - 1; i < j; i++, j --)
            {
                ch[i] = str[j];
                ch[j] = str[i];
            }

            var o = new string(ch);

            return o;
        }
    
        public static void CharGrouping()
        {
            ////1 dictionary, add data from dict to another which are not there
            ///
            var d1 = new Dictionary<string, int>();
            d1.Add("a", 1);
            d1.Add("ab", 2);
            d1.Add("ac", 3);
            d1.Add("as", 4);
            d1.Add("aa", 5);

            var d2 = new Dictionary<string, int>();
            d2.Add("z", 2);
            d2.Add("ac", 21);
            d2.Add("zf", 23);
            d2.Add("aa", 24);

            
            foreach (var x in d1.Keys)
            {
                if (!d2.ContainsKey(x))
                {
                    d2.Add(x, d1[x]);
                }
            }

            foreach (var y in d2.Keys)
            {
                Console.WriteLine(d2[y]);
            }

            var val = d2.Values.Max();

            string[] words = { "cat", "dog", "ant", "duck", "bird", "elephant", "lion" };

            // group by length and sort by alphabets inside also
            var g2 = from w in words
                     group w by w.Length into gr
                     select new
                     {
                         key = gr.Key,
                         words = gr.OrderBy(x => x).ToList()
                     };

            var groupedAndSorted = words
             .GroupBy(w => w.Length)     // 1. Group by word length
             .OrderBy(g => g.Key)        // 2. Order the groups by their key (length)
             .Select(g => new           // 3. Project into a new anonymous type
             {
                 Length = g.Key,
                 Words = g.OrderBy(w => w).ToList() // 4. Order words *within* each group alphabetically
             });


            // ⏳ 5.Find Top 3 Longest Words and also sort alphabaticallys
            string[] words2 = { "apple", "mangos", "banana", "papaya", "pear", "grapefruit", "kiwi" };
            var longestWords = words2
                    .OrderByDescending(w => w.Length)
                    .ThenBy(w => w) // Alphabetical order for same length
                    .Take(3);

            var employees = new List<Employee>
                {
                    new Employee { Id = 1, Name = "John", DepartmentId = 1, Salary = 1000 },
                    new Employee { Id = 2, Name = "Jane", DepartmentId = 2 , Salary = 1010 },
                    new Employee { Id = 3, Name = "Tom", DepartmentId = 3 , Salary = 1004 },
                    new Employee { Id = 4, Name = "Alex", DepartmentId = 1 , Salary = 1040 },
                    new Employee { Id = 5, Name = "Rohit", DepartmentId = 2 , Salary = 1050 },
                    new Employee { Id = 6, Name = "Rohit", DepartmentId = 2 , Salary = 1050 },
                     new Employee { Id = 7, Name = "Raj", DepartmentId = 4 , Salary = 1002 },
                    new Employee { Id = 8, Name = "Peter", DepartmentId = 1, Salary = 1010  },
                    new Employee { Id = 9, Name = "Allen", DepartmentId = 2 , Salary = 1003 },
                    new Employee { Id = 10, Name = "Mike", DepartmentId = 0, Salary = 1009  } // No department
                };

            var fod = employees.FirstOrDefault(e => e.Salary == 1);     //null as no match
          //var ff = employees.First(e => e.Salary == 1);  // error
            var single = employees.Single(e => e.Id == 1);  // ok
          //var single2 = employees.Single(e => e.Salary == 1050);  // error because of 2 match
          //var sof = employees.SingleOrDefault(e => e.Salary == 1050);  // error because of 2 match
            var sof2 = employees.SingleOrDefault(e => e.Salary == 999);  // null as no match

            var departments = new List<Department>
                {
                    new Department { Id = 1, DeptName = "HR" },
                    new Department { Id = 2, DeptName = "Finance" },
                    new Department { Id = 4, DeptName = "Science" },
                };

            // select emp who salary greater than 1020
            var res = from e in employees
                      where e.Salary > 1020
                      select e;

            var joinOutput = from e in employees
                     join d in departments
                     on e.DepartmentId equals d.Id into temp
                     select temp;

            foreach(var t in joinOutput)    // contains all matched elements
            {
                var x = t.FirstOrDefault();
                Console.WriteLine(x != null ?  x.DeptName : " No match");
            }

            // provide grouped data
            var groupOutput = from e in employees
                             join d in departments
                             on e.DepartmentId equals d.Id
                             group e by d.DeptName into g
                             select g;                             

            foreach (var t in groupOutput)      // contains 3 groups
            {
                var x = t.FirstOrDefault();
                Console.WriteLine(x);
            }

            //  provide only deptname and id not emp info
            var groupbyDepCount1 = from e in employees
                                  join d in departments
                                  on e.DepartmentId equals d.Id
                                  into temp
                                  from t in temp
                                  group t by t.DeptName into g
                                  select new
                                  {
                                      name = g.Key,
                                      empGroup = g
                                  };

            // Need Group by DeptName Output
            //name = HR, count = 1
            //name = Finance, count = 2
            //name = Science, count = 3

            // shows name and id
            var groupbyDepCount = from e in employees
                                  join d in departments
                                  on e.DepartmentId equals d.Id
                                  group e by d.DeptName into g
                                  select new
                                  {
                                      name = g.Key,
                                      count = g.Count()
                                  };

            // Need  Output -
            //DepartmentId = 1, TotalSalary = 4300
            //DepartmentId = 2, TotalSalary = 4500

            var groupbysalary = from e in employees
                                group e by e.DepartmentId into g
                                select new
                                {
                                    id = g.Key,
                                    salary = g.Sum(x => x.Salary)
                                };

            ////inner join
            var innerRes = from e in employees
                           join d in departments
                           on e.DepartmentId equals d.Id
                           select new
                           {
                               Id = e.Id,
                               EmpName = e.Name,
                               DepName = d.DeptName
                           };

            ////left join
            var resLeft = from e in employees
                      join d in departments
                      on e.DepartmentId equals d.Id
                      into deptGroup                // ← group join
                      from d in deptGroup.DefaultIfEmpty()
                      select new
                      {
                          Empid = e.Id,
                          Name = e.Name,
                          DeptName = d != null ? d.DeptName : "na"
                      };

            foreach (var e in resLeft)
            {
                Console.WriteLine(e.Empid + " - " + e.Name + " " + e.DeptName);
            }

            // third highest salary
            var resSalary = (from e in employees
                            group e by e.Salary
                            into temp
                            orderby temp.Key descending
                            from t in temp
                            select new
                            {
                                salary = t.Salary,
                                temp = t
                            }).Skip(2).First();

            Console.WriteLine("Third highest salary = " + resSalary.salary + " Emp name = " + resSalary.temp.Name);

            // filter out/remove duplicate

            var resGroup =  (from e in employees
                      group e by new { e.Name, e.Salary, e.DepartmentId }
                      into temp
                      where temp.Count() > 1
                      select new {
                          id = temp.Key,
                          temp = temp
                      }).First().temp.Skip(1);

            //💡 Improved LINQ Query(Keeping One, Removing Rest)
            var distinctEmployees = employees
                .GroupBy(e => new { e.Name, e.Salary, e.DepartmentId })
                .Select(g => g.First());

            var first = resGroup.FirstOrDefault();

            //string s = "skjdnsjdsjsldsdslsd";

            //var res = from x in s
            //          group x by x into temp
            //          select new { temp.Key, temp };

            //Find all users who have made the same purchase (same item, same amount) more than once.
            var purchases = new List<Purchase>
            {
                new Purchase { UserId = 1, Item = "Laptop", Amount = 1000m, PurchaseDate = DateTime.Parse("2024-01-01") },
                new Purchase { UserId = 1, Item = "Laptop", Amount = 1000m, PurchaseDate = DateTime.Parse("2024-01-15") },
                new Purchase { UserId = 1, Item = "Laptop", Amount = 1000m, PurchaseDate = DateTime.Parse("2024-01-15") },
                new Purchase { UserId = 2, Item = "Mouse", Amount = 25m, PurchaseDate = DateTime.Parse("2024-02-01") },
                new Purchase { UserId = 2, Item = "Keyboard", Amount = 45m, PurchaseDate = DateTime.Parse("2024-02-05") },
                new Purchase { UserId = 2, Item = "Mouse", Amount = 25m, PurchaseDate = DateTime.Parse("2024-02-10") },
                new Purchase { UserId = 2, Item = "Mouse", Amount = 25m, PurchaseDate = DateTime.Parse("2024-02-11") },
                new Purchase { UserId = 3, Item = "Monitor", Amount = 300m, PurchaseDate = DateTime.Parse("2024-03-01") },
                new Purchase { UserId = 3, Item = "Monitor", Amount = 300m, PurchaseDate = DateTime.Parse("2024-03-01") },
                new Purchase { UserId = 3, Item = "Monitor", Amount = 300m, PurchaseDate = DateTime.Parse("2024-04-01") },
                new Purchase { UserId = 3, Item = "Monitor", Amount = 350m, PurchaseDate = DateTime.Parse("2024-03-10") }, // different amount, won't be counted
                new Purchase { UserId = 1, Item = "Laptop", Amount = 900m, PurchaseDate = DateTime.Parse("2024-01-20") } // different amount
            };

            var duplicatePurchases = purchases.GroupBy( p => new {p.UserId, p.Item, p.Amount })
                .Where(g => g.Count() > 1)
                .Select(g => new
                {
                    UserId = g.Key.UserId,
                    Item = g.Key.Item,
                    Amount = g.Key.Amount,
                    count = g.Count(),
                });                        

            foreach (var purchase in duplicatePurchases)
            {
                Console.WriteLine("item - " + purchase.Item + " amount " + purchase.Amount + " user " + purchase.UserId + " count " + purchase.count);
            }

            // delete duplicate from purchases

            var PurchaseUnique = new HashSet<Purchase>(new PurchaseComparer());
            foreach(var item in purchases)
            {
                PurchaseUnique.Add(item);
            }
            foreach (var purchase in PurchaseUnique)
            {
                Console.WriteLine("item - " + purchase.Item + " amount " + purchase.Amount + " user " + purchase.UserId + " PurchaseDate " + purchase.PurchaseDate);
            }

            int[] arr = new int[] { 5, 9, 1, 2, 3, 7, 5, 6, 7, 3, 7, 6, 8, 5, 4, 9, 6, 2 };

            var ss = "Iam xyz Iam from Bangalore and Iam an Engineer.Bangalore is the IT capital and Iam a resident from 2020";

            var split = ss.Split(" ");
            var stringGrouped = from e in split
                                group e by e into temp
                                select new
                                {
                                    Key = temp.Key,
                                    count = temp.Count()
                                };

            foreach (var y in stringGrouped)
            {
                Console.WriteLine(y.Key.ToString() + " - " + y.count);
            }

            // for Count > 1
            var stringGrouped1 = from e in split
                                group e by e into temp
                                where temp.Count() > 1
                                select new
                                {
                                    Key = temp.Key,
                                    count = temp.Count()
                                };

            foreach (var y in stringGrouped1)
            {
                if(y.count > 1)
                Console.WriteLine(y.Key.ToString() + " - " + y.count);
            }
        }
         
        // Simulate an I/O-bound operation (like a network call or file read)
        // This method is truly asynchronous; it doesn't block a thread during the delay.
        private static async Task<string> PerformIOBoundOperation(string operationName, int delayMs)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] {operationName}: Started on Thread ID: {Thread.CurrentThread.ManagedThreadId}");
            await Task.Delay(delayMs); // Simulate actual async I/O
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] {operationName}: Finished on Thread ID: {Thread.CurrentThread.ManagedThreadId}");
            return $"{operationName} Result";
        }

        // This method will use await and is non-blocking
        private static async Task RunAsyncOperation()
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] RunAsyncOperation: Invoked on Thread ID: {Thread.CurrentThread.ManagedThreadId}");

            // When await is hit, control returns to the caller of RunAsyncOperation (which is Main in this case).
            // The Main thread will then be free to exit or continue if there's other code.
            string result = await PerformIOBoundOperation("AsyncOp", 2000); // 2-second delay

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] RunAsyncOperation: Resumed after await with: {result} on Thread ID: {Thread.CurrentThread.ManagedThreadId}");
        }

        // This method will use .Result and is blocking
        private static void RunBlockingOperation()
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] RunBlockingOperation: Invoked on Thread ID: {Thread.CurrentThread.ManagedThreadId}");

            // This line BLOCKS the calling thread (the Main thread in this example)
            // until PerformIOBoundOperation fully completes.
            string result = PerformIOBoundOperation("BlockingOp", 2000).Result; // 2-second delay

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] RunBlockingOperation: Completed with: {result} on Thread ID: {Thread.CurrentThread.ManagedThreadId}");
        }
    
        #region methods
        // get all int which are largest compared to the right side of array
        // ref , differnt from - https://www.youtube.com/watch?v=cHrH9CQ8pmY
        private static void LeadersInArray(int[] arr, int index, List<int> res, int max) // { 22, 12, 4, 0, 6 - 2, -1 } //  22, 12, 6 
        {
            for (int i = index; i < arr.Length; i++)
            {
                if ((i + 1 < arr.Count()) && arr[i + 1] > max)
                {
                    max = arr[i + 1];
                    index = i + 1;
                }

                if (i == arr.Count() - 2 || (index + 1 == arr.Length))
                {
                    res.Add(max);
                    if (index + 1 == arr.Count())
                    {
                        return;
                    }
                    LeadersInArray(arr, index + 1, res, arr[index + 1]);
                }
            }
        }

        //Another simple way
        private static List<int> LeadersInArray2(int[] arr)  // { 22, 12, 4, 0, 6 - 2, -1 } 
        {
            var res = new List<int>();
            int max = arr[arr.Length - 1];
            res.Add(max);
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                if (arr[i] > max)
                {
                    max = arr[i];
                    res.Add(max);
                }
            }

            res.Reverse();
            return res;
        }
        #endregion  methods
    }
}
public interface IA
{
      void Hello();
}
public interface IB
{
      void Hello();
}
class Test : IA, IB
{
    void IB.Hello()
    {
        Console.WriteLine("B");
    }

    void IA.Hello()
    {
        Console.WriteLine("A");
    }

    public void Hello()
    {
        Console.WriteLine("Hello to all");
    }
}

public interface IFirst
{
    void Show();
}

public interface ISecond
{
    void Show();
}

class MyClass : IFirst, ISecond
{
     void IFirst.Show()
    {
        Console.WriteLine("IFirst.Show");
    }

    void ISecond.Show()
    {
        Console.WriteLine("ISecond.Show");
    }
    public void Show()
    {
        Console.WriteLine("Hello to all");
    }
}


/*
 finding root of the number, check is connected ? and union of 2 numbers.
This method is better than QuickFindUF. Its complexity is linear for worst case
 */
class QuickUnionUF //https://www.coursera.org/learn/algorithms-part1/lecture/ZgecU/quick-union
{
    public QuickUnionUF(int[] input)
    {
        arr = new int[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            arr[i] = input[i];
        }
    }
    static int[] arr;

    public int root(int i)
    {
        while(i != arr[i])
        {
            i = arr[i];
        }
        return i;
    }

    private bool isConnected(int i, int j)
    {
        return root(i) == root(j);
    }

    private void union(int i, int j)
    {
        int p = root(i);    
        int q = root(j);

        arr[p] = q;
    }
}
class QuickFindUF //https://www.coursera.org/learn/algorithms-part1/lecture/EcF3P/quick-find
{
    //static int[] arr;
    //public QuickFindUF(int[] input)
    //{
    //    arr = new int[input.Length];
    //    for (int i=0; i < input.Length; i++)
    //    {
    //        arr[i] = input[i];
    //    }
    //}
    //public static bool connected(int p, int q)
    //{
    //    int idp = arr[p];
    //    int idq = arr[q];
    //    return idp == idq;
    //}
    //public static void union(int p, int q)  // make 3 connected to 4
    //{
    //    int idp = arr[p];   //0
    //    int idq = arr[q];   //3

    //    for(int i = 0; i < 9;i++)
    //    {
    //        if (arr[i] == idp)
    //        {
    //            arr[i] = idq; // for better efficiency we add extra line - arr[i] = arr[arr[i]] above it
    //        }
    //    }
    //}
}
class Permutations<T>
{

    //private List<T> permutation = new List<T>();
    //HashSet<T> chosen;

    //int n;
    //List<T> sequence;

    //public Permutations(IEnumerable<T> sequence)
    //{
    //    this.sequence = sequence.ToList();
    //    this.n = this.sequence.Count;
    //    chosen = new HashSet<T>();
    //}

    //public void Generate()
    //{
    //    if (permutation.Count == n)
    //    {
    //        Console.WriteLine(string.Join(",", permutation));
    //    }
    //    else
    //    {
    //        foreach (var elem in sequence)
    //        {
    //            if (chosen.Contains(elem)) continue;
    //            chosen.Add(elem);
    //            permutation.Add(elem);
    //            Generate();
    //            chosen.Remove(elem);
    //            permutation.Remove(elem);
    //        }
    //    }
    //}
}
public class LinkedList
{
    Node top;

    public class Node
    {
        public int value;
        public Node next;

        public Node(int value)
        {
            this.value = value;
        }
    }

    public void addToEnd(Node old, Node n)
    {
        if (old == null)
            old = n;
        else
        {
            Node temp = old;
            while (temp.next != null)
                temp = temp.next;
            temp.next = n;
        }
    }
}
class Organism
    {
        public Organism(string Name)
        {

        }
    }
class Animal : Organism
{
    public Animal(int Legs, string Kingdom, string Name) : base(Name)
    {

    }
}
class Cat : Animal
{
    public Cat(int Legs, string Kingdom, string Name) : base(Legs, Kingdom, Name)
    {

    }
}
class Student
{
    public int Age { get; set; }
    public string Name { get; set; }
}
public class Employee { 
    public string Name { get; set; }
    public int Id { get; set; }
    public int Exp { get; set; }
    public int Projects { get; set; }
    public int Salary { get; set; }
    public int DepartmentId { get; set; }
}

static class TicketCounter
{
    static int ticketCount;

    static TicketCounter()
    {
        Console.WriteLine("TicketCounter contructor called");
    }

    public static int GiveTicket()
    {
        Console.WriteLine("Giving ticket number --> " + ticketCount);
        ticketCount++;
        return ticketCount;
    }
}

// virtual override new tests
class A
{
    public void Test() { Console.WriteLine("A::Test()"); }  // no virtual/new keyword
}
class B : A
{
    public virtual void Test() { Console.WriteLine("B::Test()"); }
}
class C : B
{
    public C()
    {

    }
    public override void Test() { Console.WriteLine("C::Test()"); }
}
class D : C
{
    public new void Test() { Console.WriteLine("D::Test()"); }
}
public class Singleton
{
    private static Singleton _singleton;
    private static readonly object lockableObject = new object();

    private Singleton()
    {
    }

    public static Singleton GetInstance()
    {
        if (_singleton == null)
        {
            lock (lockableObject)
            {
                if (_singleton == null)
                {
                    _singleton = new Singleton();
                }
            }
        }

        return _singleton;
    }
}

//public class CustomList<T>()
//{
//    private static readonly  T[] arr = new T[0];

//    public static T[]  getList = arr;

//    public static void AddItem(T item)
//    {
//        arr[arr.Length] = item;
//    }

//    public static void RemoveItem<T>(T[] arr, T item)
//    {
//        for (int i = 0; i < arr.Length; i++)
//        {
//            if (EqualityComparer<T>.Default.Equals(arr[i], item))  // Using EqualityComparer for robust comparison
//            {
//                arr[i] = default(T);
//                break;  // If you want to stop after removing the first matching item
//            }
//        }
//    }

//   public static T FilterItem<T>(T[] arr, Func<T, bool> method)
//    {
//        for (int i = 0; i < arr.Length; i++)
//        {
//            if (method(arr[i]))
//            {
//                return arr[i];
//            }
//        }
//        return default(T);
//    }
//}
public class Node1      // // Graph by Bro code - https://youtu.be/CBYHwZcbD-s?t=10846s
{
    public char data;
    public Node1(char data)
    {
        this.data = data;
    }
}

//// adjacency matrix Graph by Bro code - https://youtu.be/CBYHwZcbD-s?t=10846
public class Graph  //adjacency matrixr
{
    int[][] matrix;
    ArrayList nodes = new ArrayList();
    public Graph(int size)
    {
        matrix = new int[size][];
        for (int i = 0; i < matrix.Length; i++)
        {
            matrix[i] = new int[size]; // Each row has 3 columns
        }
    }
    public void AddNode(Node1 node)
    {
        nodes.Add(node);
    }

    public void AddEdge(int x, int y)
    {
        matrix[x][y] = 1;
    }

    public bool CheckEdge(int x, int y)
    {
        return matrix[x][y] == 1;
    }

    internal void Print()
    {
        Console.Write("  ");
        for (int i = 0; i < nodes.Count; i++)
        {
            if (nodes[i] is Node1 item)  // Safe typecasting using pattern matching
            {
                Node1 p = (Node1)nodes[i];
                Console.Write(p.data + " ");
            }
        }
        Console.WriteLine();

        for (int i = 0; i < matrix.Length; i++)
        {
            Node1 p = (Node1)nodes[i];
            Console.Write(p.data + " ");
            for (int j = 0; j < matrix[0].Length; j++)
            {
                Console.Write(matrix[i][j]);
                Console.Write(" ");
            }

            Console.WriteLine();
        }

        Console.WriteLine(CheckEdge(1, 2));
    }

    // Bro code https://youtu.be/CBYHwZcbD-s?t=12153
    public void depthFirstSearch(int startingRow)
    {
        bool[] visited = new bool[matrix[0].Length];
        dfsHelper(visited, startingRow);
    }

    private void dfsHelper(bool[] visited, int startingRow)
    {
        if (visited[startingRow] == true) { return; }
        else
        {
            visited[startingRow] = true;
            Node1 node = nodes[startingRow] as Node1;

            Console.WriteLine(node.data + " visited");
            for (int i = 0; i < matrix.Length; i++)
            {
                if (matrix[startingRow][i] == 1)
                {
                    dfsHelper(visited, i);
                }
            }
            return;
        }
    }

    public void BreadthFirstSearch(int startingRow)
    {
        startingRow = 4;
        Queue<int> queue = new Queue<int>();
        bool[] visited = new bool[matrix.Length];

        queue.Enqueue(startingRow);
        visited[startingRow] = true;

        while (queue.Count > 0)
        {
            startingRow = queue.Dequeue();
            var node = nodes[startingRow] as Node1;
            Console.WriteLine(node.data + " visited");

            for (int i = 0; i < matrix.Length; i++)
            {
                if (matrix[startingRow][i] == 1 && !visited[i])
                {
                    queue.Enqueue(i);
                    visited[i] = true;
                }
            }
        }
    }
}

public class TestAnimal { 
    public virtual string Eat()
    {
        return "food";
    }
}

public class TestDog : TestAnimal
{
    public override string Eat()
    {
        return "flesh";
    }
}

public class Department
{
    public int Id { get; set; }
    public string DeptName { get; set; }
}

public class DiscountCalculator
{
    public double BaseCalculateDiscount(double price, string customerType)
    {
        double discount = 0;
        discount = price * 0.05;
        return price - discount;
    }

    public double VIPDiscountCalculator(double price)
    {
        double discount = 0;
        discount = price * 0.07;
        return price - discount;
    }

    public double NewDiscountCalculator(double price)
    {
        double discount = 0;
        discount = price * 0.01;
        return price - discount;
    }
}

// OCP principle, OPen closed
/*
 the base Invoice class have CalculateDiscount(customerType) method,
if we want to add new customerType then we would have to change the method

So we created class InvoiceOCP, its CalculateDiscount method takes customer 
but now customer has overriden the GetDiscount() method already.
 */
public class Invoice
{
    public double CalculateDiscount(string customerType)
    {
        if (customerType == "Regular")
            return 10;
        else if (customerType == "Premium")
            return 20;
        else
            return 0;
    }
}

public abstract class Customer
{
    public abstract double GetDiscount();
    private int test() => 5;
}

// Extension 1
public class RegularCustomer : Customer
{
    public override double GetDiscount() => 10;
  //  public int getTest() => test();     // compile error as test is private in base class
}

// Extension 2
public class PremiumCustomer : Customer
{
    public override double GetDiscount() => 20;
}

public class InvoiceOCP
{
    public double CalculateDiscount(Customer customer)
    {
        return customer.GetDiscount(); // No change needed to add new customer types
    }
}

// check LSV

public class PurchaseComparer : IEqualityComparer<Purchase>
{
    public bool Equals(Purchase x, Purchase y)
    {
        return x.UserId == y.UserId &&
               x.Item == y.Item &&
               x.Amount == y.Amount &&
               x.PurchaseDate == y.PurchaseDate;
    }

    public int GetHashCode([DisallowNull] Purchase obj)
    {
        return HashCode.Combine(obj.UserId, obj.Item, obj.Amount, obj.PurchaseDate);
    }
}

public class Program1
{
    public int m1(int i)
    {
        return m2(5);
    }

    public int m2(int i)
    {
        var p = new Program1();
        return i * 5;
    }   
}