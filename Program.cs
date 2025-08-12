namespace Assignment_6._2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[][] nums = [[1, 2, 3, 4], [-1, 1, 0, -3, 3]];

            foreach (int[] row in nums)
            {
                int[] answer = ProductExceptSelf(row);

                foreach (int i in answer)
                {
                    Console.Write($"{i} ");
                }
                Console.WriteLine();
            }
        }

        static int[] ProductExceptSelf(int[] nums)
        {
            int[] answer = new int[nums.Length];

            for (int i = 0; i < nums.Length; i++)
            {
                answer[i] = 1;
                for (int j = 0; j < nums.Length; j++)
                {
                    if (j != i)
                    {
                        answer[i] *= nums[j];
                    }
                }
            }

            return answer;
        }
    }
}
