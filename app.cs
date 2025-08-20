public class Solution {
    public int FindTargetSumWays(int[] nums, int target) {
        Dictionary<int, int> dp = new Dictionary<int, int>();
        dp.Add(0, 1);

        foreach(int num in nums) {
            Dictionary<int, int> temp = new Dictionary<int, int>();
            foreach(KeyValuePair<int, int> kv in dp) {
                if(temp.ContainsKey(kv.Key + num)) 
                {
                    temp[kv.Key + num] += kv.Value;
                }
                else
                {
                    temp.Add(kv.Key + num, kv.Value);
                }
                if(temp.ContainsKey(kv.Key - num)) 
                {
                    temp[kv.Key - num] += kv.Value;
                }
                else
                {
                    temp.Add(kv.Key - num, kv.Value);
                }
            }
            dp = temp;
        }

        if(dp.ContainsKey(target)) {
            return dp[target];
        } else {
            return 0;
        }
    }
}