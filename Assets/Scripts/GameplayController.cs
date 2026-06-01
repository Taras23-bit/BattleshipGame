using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Сцена бою (hot-seat). Поточний гравець стріляє по полю суперника.
// Показуємо власне поле (свої кораблі) і поле суперника (кораблі сховані).
public class GameplayController : MonoBehaviour
{
    public BoardView myBoardView;       // поле поточного гравця (свої кораблі видно)
    public BoardView enemyBoardView;    // поле суперника (стріляємо сюди)
    public TextMeshProUGUI infoText;    // чий хід / результат
    public TextMeshProUGUI shipsText;   // лічильник кораблів

    private int currentPlayer = 1;      // хто зараз стріляє

    void Start()
    {
        enemyBoardView.OnCellClicked += OnEnemyCellClicked;
        RefreshBoards();
    }

    // Дошка поточного гравця
    Board MyBoard => currentPlayer == 1 ? GameData.boardPlayer1 : GameData.boardPlayer2;
    // Дошка суперника (по ній стріляємо)
    Board EnemyBoard => currentPlayer == 1 ? GameData.boardPlayer2 : GameData.boardPlayer1;

    // Постріл по клітинці поля суперника
    void OnEnemyCellClicked(int x, int y)
    {
        ShotResult result = EnemyBoard.Shoot(x, y);
        if (!result.valid) return;       // повторний клік або поза межами

        GameData.totalMoves++;
        RefreshBoards();

        // Перевірка перемоги
        if (EnemyBoard.AllSunk())
        {
            GameData.winner = currentPlayer;
            SceneManager.LoadScene("GameOver");
            return;
        }

        // Якщо промах — хід переходить іншому гравцю
        if (!result.hit)
        {
            SwitchPlayer();
        }
        // Якщо влучання — той самий гравець стріляє ще раз (класичне правило)
    }

    // Зміна гравця (hot-seat)
    void SwitchPlayer()
    {
        currentPlayer = currentPlayer == 1 ? 2 : 1;
        RefreshBoards();
    }

    // Перемалювати обидва поля й оновити тексти
    void RefreshBoards()
    {
        myBoardView.Render(MyBoard, false);     // свої кораблі видно
        enemyBoardView.Render(EnemyBoard, true); // кораблі суперника сховані

        if (infoText != null)
            infoText.text = $"Хід гравця {currentPlayer}. Стріляйте по полю суперника →";

        if (shipsText != null)
            shipsText.text = $"Ваш флот: {MyBoard.AliveShipsCount()}   |   Флот суперника: {EnemyBoard.AliveShipsCount()}";
    }
}