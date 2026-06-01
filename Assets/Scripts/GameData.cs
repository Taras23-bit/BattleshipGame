using UnityEngine;

// Статичне сховище — живе між сценами.
// Зберігає поля обох гравців і службові дані для hot-seat.
public static class GameData
{
    public static Board boardPlayer1;   // флот гравця 1
    public static Board boardPlayer2;   // флот гравця 2

    public static int winner = 0;       // 0 = гри ще нема, 1 або 2 = переможець
    public static int totalMoves = 0;   // лічильник ходів за партію

    // Скинути все перед новою грою
    public static void Reset()
    {
        boardPlayer1 = new Board();
        boardPlayer2 = new Board();
        winner = 0;
        totalMoves = 0;
    }
}