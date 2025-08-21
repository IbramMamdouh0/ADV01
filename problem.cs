using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ADV01.Properties
{
    public class problem
    {
        public static List<int> geteven(List<int> numbers)
        {
            List<int> result = new List<int>();
            foreach (int n in numbers)
            {
                if (n % 2 == 0)
                    result.Add(n);
            }
            return result;
        }
        public static int firstunique(string input)
        {
            Dictionary<char, int> freq = new Dictionary<char, int>();

            foreach (char c in input)
            {
                if (freq.ContainsKey(c))
                    freq[c]++;
                else
                    freq[c] = 1;
            }

            for (int i = 0; i < input.Length; i++)
            {
                if (freq[input[i]] == 1)
                    return i;
            }
            return -1;
        }
    }
}
