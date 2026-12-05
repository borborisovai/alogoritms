using System.Numerics;

namespace DynamicPrograming;

public static class Tetos
{
    public static BigInteger Calculate(int m, int n)
    {
        if (m <= 0 || n <= 0) return 0;

        int h = Math.Min(m, n);
        int w = Math.Max(m, n);

        long[] pow3 = new long[h + 1];
        pow3[0] = 1;
        for (int i = 1; i <= h; i++) pow3[i] = pow3[i - 1] * 3;

        long totalProfiles = pow3[h];
        Dictionary<long, BigInteger> dp = new() { [0] = 1 };

        for (int col = 0; col < w; col++)
        {
            for (int row = 0; row < h; row++)
            {
                Dictionary<long, BigInteger> nextDp = new();
                long pRow = pow3[row];

                void Add(long state, BigInteger count)
                {
                    nextDp[state] = nextDp.GetValueOrDefault(state, BigInteger.Zero) + count;
                }

                foreach ((long state, BigInteger ways) in dp)
                {
                    long vert = state / totalProfiles;
                    long profile = state % totalProfiles;
                    long d = (profile / pRow) % 3;

                    if (vert > 0)
                    {
                        if (d == 0)
                            Add((vert - 1) * totalProfiles + profile, ways);
                    }
                    else if (d > 0)
                    {
                        Add(profile - pRow, ways);
                    }
                    else
                    {
                        if (col + 1 < w) Add(profile + pRow, ways);                 // 1x2 горизонтально
                        if (col + 2 < w) Add(profile + 2 * pRow, ways);             // 1x3 горизонтально
                        if (row + 1 < h) Add(totalProfiles + profile, ways);        // 2x1 вертикально
                        if (row + 2 < h) Add(2 * totalProfiles + profile, ways);    // 3x1 вертикально
                    }
                }

                dp = nextDp;
            }
        }

        return dp.GetValueOrDefault(0, BigInteger.Zero);
    }
}
