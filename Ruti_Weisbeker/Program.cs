using Ruti_Weisbeker;
using System;
class Program
{
    //Question 1:
    public static int FindMaxSubarraySum(int[] nums)
    {
        if (nums == null || nums.Length == 0)
        {
            return 0;
        }

        int currentMax = nums[0];
        int globalMax = nums[0];

        for (int i = 1; i < nums.Length; i++)
        {
            currentMax = Math.Max(nums[i], currentMax + nums[i]);

            if (currentMax > globalMax)
            {
                globalMax = currentMax;
            }
        }

        return globalMax;
    }
    //Question 3:
    public static int MinRemovalsToNonDecreasing(LinkedList<int> list)
    {
        if (list == null || list.Count == 0) return 0;
        List<int> tails = new List<int>();
        foreach (int x in list)
        {
            int pos = BinarySearchForFirstGreater(tails, x);
            if (pos == tails.Count)
            {
                tails.Add(x);
            }
            else
            {
                tails[pos] = x;
            }
        }
        return list.Count - tails.Count;
    }
    private static int BinarySearchForFirstGreater(List<int> tails, int val)
    {
        int low = 0;
        int high = tails.Count;

        while (low < high)
        {
            int mid = low + (high - low) / 2;

            if (tails[mid] <= val)
            {
                low = mid + 1;
            }
            else
            {
                high = mid;
            }
        }
        return low;
    }
    //Question 4:
    public static int CountSubarraysWithSum(int[] nums, int x)
    {
        if (nums == null) return 0;

        Dictionary<int, int> prefixSumCounts = new Dictionary<int, int>();
        prefixSumCounts[0] = 1;
        int currentSum = 0;
        int totalSubarrays = 0;

        foreach (int num in nums)
        {
            currentSum += num;
            int target = currentSum - x;

            if (prefixSumCounts.ContainsKey(target))
            {
                totalSubarrays += prefixSumCounts[target];
            }
            if (prefixSumCounts.ContainsKey(currentSum))
            {
                prefixSumCounts[currentSum]++;
            }
            else
            {
                prefixSumCounts[currentSum] = 1;
            }
        }

        return totalSubarrays;
    }
    //Question 5:
    public static int GetMinEggsToEnsureBoth(int n, int t, int s)
    {
        int eggsWithoutToy = n - t;
        int eggsWithoutSticker = n - s;

        return Math.Max(eggsWithoutToy, eggsWithoutSticker) + 1;
    }

    static void Main(string[] args)
    {
        //RunExercise1
        int[] exampleArray = { -2, 1, -3, 4, -1, 2, 1, -5, 4 };

        int result = FindMaxSubarraySum(exampleArray);

        Console.WriteLine("--- תרגיל 1 ---");
        Console.WriteLine($"המערך: [{string.Join(", ", exampleArray)}]");
        Console.WriteLine($"הסכום המקסימלי שנמצא: {result}");

        //RunExercise2
        SmartArray sa = new SmartArray(5);

        sa.Set(0, 10);
        sa.Set(1, 20);
        sa.SetAll(100);
        sa.Set(2, 50);

        Console.WriteLine(sa.Get(0));
        Console.WriteLine(sa.Get(2));

        //RunExercise3
        LinkedList<int> myList = new LinkedList<int>(new[] { 10, 2, 2, 5, 3, 7, 101, 18 });

        int toRemove = MinRemovalsToNonDecreasing(myList);

        Console.WriteLine($"--- תרגיל 3 ---");
        Console.WriteLine($"מספר איברים מינימלי למחיקה: {toRemove}");

        //RunExercise4
        int[] arr = { 1, 1, 1 };
        int x = 2;

        int count = CountSubarraysWithSum(arr, x);

        Console.WriteLine($"--- תרגיל 4 ---");
        Console.WriteLine($"מספר תת-המערכים שסכומם {x} הוא: {count}");

        //RunExercise5
        
        int n = 10; // סך הכל ביצים
        int t = 7;  // צעצועים
        int s = 8;  // מדבקות

        int result5 = GetMinEggsToEnsureBoth(n, t, s);

        Console.WriteLine($"--- תרגיל 5 ---");
        Console.WriteLine($"מספר הביצים שיש לקחת כדי להבטיח את שניהם: {result}");
        
    }
}

