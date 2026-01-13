using System;
using System.Collections.Generic;

class PowerSum
{
    static void Sum()
    {
        Console.WriteLine(CalculatePowerSum(1, 5));
    }

    static string CalculatePowerSum(int i, int j)
    {
           string total = "0";



        for (int k = i; k <= j; k++)
        {
            string power = Power(k.ToString(), k);
            total = AddStrings(total, power);
        }

            return total;
    }

    static string Power(string baseNum, int exponent)
    {
          string result = "1";
        for (int i = 0; i < exponent; i++)
        {
            result = MultiplyStrings(result, baseNum);
        }
           
         return result;
    }

    static string AddStrings(string num1, string num2)
    {
           List<char> result = new List<char>();
          int carry = 0, i = num1.Length - 1, j = num2.Length - 1;

        while (i >= 0 || j >= 0 || carry > 0)
        {
              int digit1 = i >= 0 ? num1[i--] - '0' : 0;
             int digit2 = j >= 0 ? num2[j--] - '0' : 0;

            int sum = digit1 + digit2 + carry;
            result.Insert(0, (char)(sum % 10 + '0'));
            carry = sum / 10;
        }

          return new string(result.ToArray());
    }

    static string MultiplyStrings(string num1, string num2)
    {
        int n = num1.Length, m = num2.Length;
        int[] result = new int[n + m];

        for (int i = n - 1; i >= 0; i--)
        {
            for (int j = m - 1; j >= 0; j--)
            {
                int mul = (num1[i] - '0') * (num2[j] - '0');
                int sum = mul + result[i + j + 1];

                result[i + j + 1] = sum % 10;
                result[i + j] += sum / 10;
            }
        }

       
        var sb = new System.Text.StringBuilder();
        foreach (int digit in result)
        {
            if (sb.Length == 0 && digit == 0) continue;
            sb.Append(digit);
        }

        return sb.Length == 0 ? "0" : sb.ToString();
    }
}
