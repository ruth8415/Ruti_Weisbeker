static int MaxSubarraySum(int[] nums)
{
    int currentMax = nums[0];
    int globalMax = nums[0];

    for (int i = 1; i < nums.Length; i++)
    {
        // האם להמשיך את הרצף או להתחיל מחדש מהאיבר הנוכחי?
        currentMax = Math.Max(nums[i], currentMax + nums[i]);
        globalMax = Math.Max(globalMax, currentMax);
    }
    return globalMax;
}
class SmartArray
{
    private struct Entry { public int Val; public int Version; }
    private Entry[] _data;
    private int _allVal, _allVersion, _counter;

    public SmartArray(int size)
    {
        _data = new Entry[size];
        _allVersion = -1;
    }

    public void Set(int key, int val)
    {
        _data[key] = new Entry { Val = val, Version = _counter++ };
    }

    public int Get(int key)
    {
        // אם הגרסה של התא ישנה מהגרסה הגלובלית - החזר את ערך ה-SetAll
        return _data[key].Version > _allVersion ? _data[key].Val : _allVal;
    }

    public void SetAll(int val)
    {
        _allVal = val;
        _allVersion = _counter++;
    }
}
static int LongestNonDecreasing(List<int> list)
{
    if (list.Count == 0) return 0;
    List<int> tails = new List<int>();

    foreach (int x in list)
    {
        // חיפוש בינארי למציאת המיקום המתאים
        int pos = tails.BinarySearch(x);
        if (pos < 0) pos = ~pos;

        // כדי שזה יהיה Non-decreasing (ולא רק Increasing), 
        // נטפל במקרה של איברים שווים
        while (pos < tails.Count && tails[pos] == x) pos++;

        if (pos == tails.Count) tails.Add(x);
        else tails[pos] = x;
    }
    return tails.Count; // זה מספר האיברים המקסימלי שניתן להשאיר
}
static int CountSubarraysWithSum(int[] nums, int x)
{
    var counts = new Dictionary<int, int> { { 0, 1 } };
    int currentSum = 0, totalSubarrays = 0;

    foreach (int num in nums)
    {
        currentSum += num;
        // אם (currentSum - x) קיים במילון, מצאנו תת-מערך שסכומו x
        if (counts.ContainsKey(currentSum - x))
            totalSubarrays += counts[currentSum - x];

        counts[currentSum] = counts.GetValueOrDefault(currentSum, 0) + 1;
    }
    return totalSubarrays;
}