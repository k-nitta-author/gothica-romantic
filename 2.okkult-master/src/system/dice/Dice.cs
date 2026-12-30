using Godot;
using System;

public class Dice
{


    public static int Roll(int sides, int pool_size = 1)
    {

        if (sides < 1)
        {
            throw new ArgumentException("Number of sides must be greater than 0.");
        }

        if (pool_size < 1)
        {
            throw new ArgumentException("Pool size must be greater than 0.");
        }

        Random random = new Random();

        int result = random.Next(1, sides + 1);

        return result;
    }

    public static void GetMaxRollResult()
    {

    }

    public static void GetMinRollResult()
    {

    }

}
