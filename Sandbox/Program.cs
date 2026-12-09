List<int> nums = [4, 8, 15];
nums.Add(16);
nums.Remove(8);
Console.WriteLine($"{nums.Count} {nums[1]} {nums.IndexOf(4)}");