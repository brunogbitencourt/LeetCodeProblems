
/*
 Two Sum:
 Given an integer array nums and an integer target, return the indices 
 of two distinct numbers such that they add up to target. You may assume 
 that each input has exactly one solution, and you may not use the same 
 element twice.
 
Input:	nums = [2,7,11,15], target = 9
Output:	[0,1]
Explanation	nums[0] + nums[1] = 2 + 7 = 9. 

Restrictions: 2 <= nums.length <= 10^4; -10^9 <= nums[i] <= 10^9.
 */

int [] nums = [2, 4, 5, 8, 10, 9];
int target = 9;
int [] output = TwoSum(nums, target);

for(int i=0; i<output.Length; i++)
    Console.WriteLine(output[i]);

// O(n^2) implementation
// O(1) space
//int[] TwoSum(int[] nums, int target)
//{
//    int[] output;

//    for (int i = 0; i<nums.Length; i++)
//    {
//        for (int j = i+1; j<nums.Length; j++)
//        {
//            if (nums[i] + nums[j] == target)
//            {
//                return [i, j];
//            }
//        }
//    }
//    return [];
//}

// O(n) solution
// O(n) space
int[]TwoSum(int[] nums, int target){

    Dictionary<int, int> seen = new Dictionary<int, int> ();

    for(int i=0; i<nums.Length; i++)
    {
        int current = nums[i];
        int complement = target - current;

        if (seen.ContainsKey(complement))
        {
            return [seen[complement], i];
        }

        seen[current] = i;    }

    return [];
}

