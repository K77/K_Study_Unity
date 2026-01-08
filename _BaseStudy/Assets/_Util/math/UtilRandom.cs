using System.Collections;
using System.Collections.Generic;
using System;

public class UtilRandom
{
	static Random RND = new Random();
	public static int draw(List<int> param)
	{
		int all = 0;
		for (int i=0;i<param.Count;i++)
		{
			all += param[i];
		}
		int rand = RND.Next(all);
		all = 0;
		for (int i = 0; i < param.Count; i++)
		{
			all += param[i];
			if (rand<all)
			{
				return i;
			}
		}
		return param.Count - 1;
	}
	public static int GetInt(int i)
	{
		return RND.Next(i);
	}
    public static bool Success(int rate)
    {
        int r = RND.Next(1, 101);
        return r <= rate;
    }
}
