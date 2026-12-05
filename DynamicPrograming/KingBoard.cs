namespace DynamicPrograming;

public static class KingBoard
{
    public static long CountDownRight(int n, int m)
    {
        long[,] board = new long[n, m];
        board[0, 0] = 1;

        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < m; c++)
            {
                if (r == 0 && c == 0) continue;
                if (r > 0) board[r, c] += board[r - 1, c];
                if (c > 0) board[r, c] += board[r, c - 1];
                //Console.WriteLine($"[DBG]<A> R: {r} C:{c} board: {board[r, c]}");
            }
        }

        return board[n - 1, m - 1];
    }

    public static long CountWithDiagonal(int n, int m)
    {
        long[,] board = new long[n, m];
        board[0, 0] = 1;

        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < m; c++)
            {
                if (r == 0 && c == 0) continue;
                if (r > 0) board[r, c] += board[r - 1, c];
                if (c > 0) board[r, c] += board[r, c - 1];
                if (r > 0 && c > 0) board[r, c] += board[r - 1, c - 1];
                //Console.WriteLine($"[DBG]<B> R: {r} C:{c} board: {board[r, c]}");
            }
        }

        return board[n - 1, m - 1];
    }
}
