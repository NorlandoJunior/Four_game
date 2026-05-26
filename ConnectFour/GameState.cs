namespace ConnectFour;

public enum Player { None = 0, Player1 = 1, Player2 = 2 }

public class GameState
{
    public enum WinState { NoWin, Player1_Wins, Player2_Wins, Tie }

    private Player[,] board = new Player[6, 7];
    private int turnCount = 0;

    public Player PlayerTurn => (turnCount % 2 == 0) ? Player.Player1 : Player.Player2;
    public int CurrentTurn => turnCount;

    public void ResetBoard()
    {
        Array.Clear(board);
        turnCount = 0;
    }

    public byte PlayPiece(byte col)
    {
        if (col > 6) throw new ArgumentException("Invalid column");

        byte landingRow = 0;
        bool columnFull = true;

        for (byte row = 0; row < 6; row++)
        {
            if (board[row, col] == Player.None)
            {
                landingRow = row;
                columnFull = false;
            }
        }

        if (columnFull) throw new ArgumentException("Column is full");

        board[landingRow, col] = PlayerTurn;
        turnCount++;

        return landingRow;
    }

    public WinState CheckForWin()
    {
        // Check horizontal
        for (int r = 0; r < 6; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                if (board[r, c] != Player.None && 
                    board[r, c] == board[r, c + 1] && 
                    board[r, c] == board[r, c + 2] && 
                    board[r, c] == board[r, c + 3])
                {
                    return board[r, c] == Player.Player1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                }
            }
        }

        // Check vertical
        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 7; c++)
            {
                if (board[r, c] != Player.None && 
                    board[r, c] == board[r + 1, c] && 
                    board[r, c] == board[r + 2, c] && 
                    board[r, c] == board[r + 3, c])
                {
                    return board[r, c] == Player.Player1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                }
            }
        }

        // Check diagonal (down-right)
        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                if (board[r, c] != Player.None && 
                    board[r, c] == board[r + 1, c + 1] && 
                    board[r, c] == board[r + 2, c + 2] && 
                    board[r, c] == board[r + 3, c + 3])
                {
                    return board[r, c] == Player.Player1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                }
            }
        }

        // Check diagonal (up-right)
        for (int r = 3; r < 6; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                if (board[r, c] != Player.None && 
                    board[r, c] == board[r - 1, c + 1] && 
                    board[r, c] == board[r - 2, c + 2] && 
                    board[r, c] == board[r - 3, c + 3])
                {
                    return board[r, c] == Player.Player1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                }
            }
        }

        // Check for tie
        if (turnCount == 42) return WinState.Tie;

        return WinState.NoWin;
    }
}