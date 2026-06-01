using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Сцена розстановки: гравець ставить флот кліком, R повертає корабель.
// Hot-seat: спершу розставляє гравець 1, потім гравець 2.
public class ShipPlacer : MonoBehaviour
{
    public BoardView boardView;          // поле для розстановки
    public TextMeshProUGUI infoText;     // підказка (хто ставить, який корабель)
    public Button startButton;           // кнопка "Готово"

    private Board board;
    private bool horizontal = true;      // орієнтація поточного корабля
    private List<int> queue;             // черга розмірів кораблів для розстановки
    private int currentPlayer = 1;       // 1 або 2

    void Start()
    {
        boardView.OnCellClicked += TryPlace;
        startButton.gameObject.SetActive(false);
        BeginPlayer(1);
    }

    void Update()
    {
        // Поворот корабля клавішею R
        if (Input.GetKeyDown(KeyCode.R))
        {
            horizontal = !horizontal;
            UpdateInfo();
        }
    }

    // Почати розстановку для гравця
    void BeginPlayer(int player)
    {
        currentPlayer = player;
        board = new Board();

        // Черга кораблів за класичним флотом: 4,3,3,2,2,2,1,1,1,1
        queue = new List<int>();
        foreach (var kv in Board.Fleet)
            for (int i = 0; i < kv.Value; i++)
                queue.Add(kv.Key);

        horizontal = true;
        boardView.Render(board, false);
        boardView.SetInteractable(true);
        startButton.gameObject.SetActive(false);
        UpdateInfo();
    }

    // Спроба поставити корабель у клітинку (x,y)
    void TryPlace(int x, int y)
    {
        if (queue.Count == 0) return;

        int size = queue[0];
        if (board.CanPlace(x, y, size, horizontal))
        {
            board.PlaceShip(x, y, size, horizontal);
            queue.RemoveAt(0);
            boardView.Render(board, false);
            UpdateInfo();

            if (queue.Count == 0)
                FinishPlacement();
        }
        // якщо не можна — просто ігноруємо клік
    }

    // Усі кораблі розставлені
    void FinishPlacement()
    {
        boardView.SetInteractable(false);
        startButton.gameObject.SetActive(true);
        if (infoText != null)
            infoText.text = $"Гравець {currentPlayer}: флот готовий! Натисніть «Готово».";
    }

    // Кнопка "Готово"
    public void OnStartButton()
    {
        // зберігаємо поле поточного гравця
        if (currentPlayer == 1) GameData.boardPlayer1 = board;
        else GameData.boardPlayer2 = board;

        if (currentPlayer == 1)
        {
            BeginPlayer(2);   // тепер розставляє гравець 2
        }
        else
        {
            SceneManager.LoadScene("Gameplay");  // обидва готові -> бій
        }
    }

    // Оновити підказку
    void UpdateInfo()
    {
        if (infoText == null) return;
        if (queue.Count > 0)
        {
            string orient = horizontal ? "горизонтально" : "вертикально";
            infoText.text = $"Гравець {currentPlayer}. Корабель {queue[0]}-палубний ({orient}). R — поворот.";
        }
    }
}