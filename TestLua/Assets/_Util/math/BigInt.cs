using UnityEngine;
using System.Numerics;
using System.Collections.Generic;

public class BigInt 
{
    static string[] unit = {"", "", "K", "M", "B", "T", "Q", "aa", "ab", "ac", "ad", "ae", "af", "ag", "ah", "ai", "aj", "ak", "al", "am", "an"
        , "ao", "ap", "aq", "ar", "as", "at", "au", "av", "aw", "ax", "ay", "az", "ba", "bb", "bc", "bd", "be", "bf", "bg", "bh", "bi", "bj"
        , "bk", "bl", "bm", "bn", "bo", "bp", "bq", "br", "bs", "bt", "bu", "bv", "bw", "bx", "by", "bz", "ca", "cb", "cc"
        , "cd", "ce", "cf", "cg", "ch", "ci", "cj", "ck", "cl", "cm", "cn", "co", "cp", "cq", "cr", "cs", "ct", "cu", "cv"
        , "cw", "cx", "cy", "cz"};

    BigInteger num = BigInteger.MinusOne;
    string str = null;
    public string Str
    {
        get
        {
            if (string.IsNullOrEmpty(str))
                str = num.ToString();

            return str;
        }
    }

    int validDigit = 4;
    public override string ToString()
    {
        if (num == 0)
            return "0.00";

        System.Text.StringBuilder result = new System.Text.StringBuilder();
        string temp = num.ToString();

        int digits = temp.Length / 3;
		if (temp.Length>200)
		{
			Debug.Log("asdfadsf");
		}
        if (digits > 0 && temp.Length % 3 == 0)
        {
            digits--;
        }
        if (digits == 0)
        {
            string r = ((float)num / 1000f).ToString();
            if (r.Length > validDigit)
            {
                result.Append(r.Substring(0, validDigit + 1));
            }
            else   //不足两位小数
            {
                result.Append(r);
                for (int i = 0; i <= validDigit - r.Length; i++)
                {
                    result.Append(0);
                }
            }
        }
        else
        {
            string r = temp.Substring(0, temp.Length - 3 * digits);
			if (digits>84)
			{
				result = new System.Text.StringBuilder("Max");
			}
            else if (temp.Length >= validDigit)
                result.Append(r).Append(".").Append(temp.Substring(r.Length, validDigit - r.Length)).Append(unit[digits]);
            else
                result.Append(r).Append(".").Append(temp.Substring(r.Length, temp.Length - r.Length)).Append(unit[digits]);
        }

        return result.ToString();
    }

    public BigInt(string s) {
        str = s;
        num = BigInteger.Parse(str);
    }
    private BigInt(BigInteger i)
    {
        num = i;
    }
    public static BigInt zero = new BigInt(0);
    public static BigInt one = new BigInt(1);
    public static BigInt big = new BigInt("9999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999");
	public static BigInt operator +(BigInt b, BigInt c)
    {
        BigInteger bigInteger = b.num + c.num;
        return new BigInt(bigInteger);
    }
    public static BigInt operator -(BigInt b, BigInt c)
    {
        BigInteger bigInteger = b.num - c.num;
        return new BigInt(bigInteger);
    }
    public static BigInt operator *(BigInt b, int c)
    {
        BigInteger bigInteger = b.num * c;
        return new BigInt(bigInteger);
    }
	public static BigInt operator *(BigInt b, long c)
	{
		BigInteger bigInteger = b.num * c;
		return new BigInt(bigInteger);
	}
	public static BigInt operator *(BigInt b, float c)
    {
        long a = (long)(Mathf.Round(c * 1000));
        BigInteger bigInteger = b.num * a;
        return new BigInt(bigInteger/1000);
    }
    public static BigInt operator *(BigInt b, BigInt c)
    {
        return new BigInt(b.num * c.num / 1000);    //除以1000是因为我们的1实际上是1000
    }

    public static BigInt operator /(BigInt b, int c)
    {
        BigInteger bigInteger = b.num / c;
        return new BigInt(bigInteger);
	}
	static int devideBit = 2;
    static int valueBit = 3;
    public static float operator /(BigInt b, BigInt c)
    {
        if (c == zero)
            return float.PositiveInfinity;
        if (b == c)
            return 1;
        if (b > c)
        {
            float value = c / b;
            if (value != 0)
                return 1 / value;

            return float.MaxValue;
        }

        if (c.Str.Length - b.Str.Length > devideBit)
            return 0;
        else {
            float tempB, tempC;
            if (b.num < 0)
                tempB = float.Parse(b.Str.Substring(0, valueBit + 1));
            else
                tempB = float.Parse(b.Str.Substring(0, valueBit));
            if (c.num < 0)
                tempC = float.Parse(c.Str.Substring(0, valueBit + c.Str.Length - b.Str.Length + 1));
            else
                tempC = float.Parse(c.Str.Substring(0, valueBit + c.Str.Length - b.Str.Length));

            return tempB / tempC;
        }
    }

    public static bool operator >(BigInt b, BigInt c)
    {
        return b.num>c.num;
    }
    public static bool operator <(BigInt b, BigInt c)
    {
        return b.num < c.num;
    }
    public static bool operator >=(BigInt b, BigInt c)
    {
        return b.num >= c.num;
    }
    public static bool operator <=(BigInt b, BigInt c)
    {
        return b.num <= c.num;
    }
    public static bool operator ==(BigInt b, BigInt c)
    {
        return b.num == c.num;
    }
    public static bool operator !=(BigInt b, BigInt c)
    {
        return b.num != c.num;
	}

    public BigInt FloorToInt()
    {
        return new BigInt(num / 1000 * 1000);
    }
    public BigInt divide(BigInt a)
    {
        return new BigInt(this.num * 1000 / a.num);    //乘以1000是因为我们的1实际上是1000, 如果就是想要求两个大数之间的真实比值，请不要直接使用此方法。
    }
    public BigInt Sqrt()
    {
        int front, behind;
        if (Str.Length > 8)
        {
            front = int.Parse(Str.Substring(0, Str.Length % 2 == 0 ? 8 : 7));
            behind = (str.Length - 7) / 2;
        }
        else
        {
            front = int.Parse(Str);
            behind = 0;
        }
        front = Mathf.RoundToInt(Mathf.Sqrt(front));
        System.Text.StringBuilder temp = new System.Text.StringBuilder();
        temp.Append(front);
        for (int i = 0; i < behind; i++)
        {
            temp.Append(0);
        }

        return new BigInt(temp.ToString());
    }
    public static double Log(BigInt value, float baseNum)
    {
        return BigInteger.Log(value.num, baseNum);
    }
    public BigInt Multiple(List<int> arr)
	{
		if (arr == null || arr.Count == 0)
        {
            return this;
        }
        long all = 1;
		long tmp = 1;
        BigInt result = new BigInt(Str);
		for (int i = 0; i < arr.Count; i++)
        {
            tmp = all;
            all *= arr[i];
            if (long.MaxValue / tmp < arr[i])
            {
                all = arr[i];
                result *= tmp;
				tmp = all;
			}
            else
                tmp = all;
        }
        result *= tmp;

        return result;
    }

    public int EstimateTimesDigits(BigInt small)
    {
        return this.Str.Length - small.Str.Length;
    }
}