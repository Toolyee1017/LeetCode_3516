using System;

public class Solution
{

    static void Main(string[] args)
    {
        Console.WriteLine("請輸入X的位置:");
        string xp = Console.ReadLine();
        int x = Convert.ToInt32(xp);

        Console.WriteLine("請輸入Y的位置:");
        string yp = Console.ReadLine();
        int y = Convert.ToInt32(yp);

        Console.WriteLine("請輸入Z的位置:");
        string zp = Console.ReadLine();
        int z = Convert.ToInt32(zp);


        int result = findCloset(x, y, z);

        Console.WriteLine($"{result}");
    }


   static int findCloset(int x, int y, int z)
    {

        int dx = x - z;
        int dy = y - z;

        if (dx < 0) dx = -dx;
        if (dy < 0) dy = -dy;

        if (dx < dy)
        {
            return 1;
        }
        else if (dy < dx)
        {
            return 2;
        }
        else
        {
            return 0;
        }
    }
}