using System;
using UnityEngine;
using UnityEngine.UI;

// Малює сітку 10x10 з кнопок і повідомляє про кліки через подію OnCellClicked
public class BoardView : MonoBehaviour
{
    public GridLayoutGroup grid;     // контейнер-сітка (призначимо в Inspector)
    public Button cellPrefab;        // префаб однієї клітинки (призначимо в Inspector)

    private Button[,] cells = new Button[Board.SIZE, Board.SIZE];

    // Подія: повідомляє координати клітинки, по якій клікнули
    public event Action<int, int> OnCellClicked;

    // Кольори станів клітинки
    private readonly Color colorEmpty = new Color(0.15f, 0.35f, 0.6f);  // вода
    private readonly Color colorShip  = new Color(0.4f, 0.4f, 0.4f);    // корабель
    private readonly Color colorHit   = new Color(0.85f, 0.2f, 0.2f);   // влучання
    private readonly Color colorMiss  = new Color(0.8f, 0.85f, 0.9f);   // промах

    void Awake()
    {
        BuildGrid();
    }

    // Створює 100 кнопок-клітинок
    void BuildGrid()
    {
        if (grid != null)
        {
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = Board.SIZE;
        }

        for (int y = 0; y < Board.SIZE; y++)
        {
            for (int x = 0; x < Board.SIZE; x++)
            {
                Button btn = Instantiate(cellPrefab, grid.transform);
                int cx = x, cy = y;                       // локальні копії для замикання
                btn.onClick.AddListener(() => OnCellClicked?.Invoke(cx, cy));
                cells[x, y] = btn;
            }
        }
    }

    // Перемалювати поле за станом дошки.
    // hideShips=true ховає кораблі (для поля суперника в бою).
    public void Render(Board board, bool hideShips)
    {
        for (int y = 0; y < Board.SIZE; y++)
        {
            for (int x = 0; x < Board.SIZE; x++)
            {
                CellState s = board.grid[x, y];
                Color c = colorEmpty;

                switch (s)
                {
                    case CellState.Empty: c = colorEmpty; break;
                    case CellState.Ship:  c = hideShips ? colorEmpty : colorShip; break;
                    case CellState.Hit:   c = colorHit; break;
                    case CellState.Miss:  c = colorMiss; break;
                }

                var img = cells[x, y].GetComponent<Image>();
                if (img != null) img.color = c;
            }
        }
    }

    // Увімкнути/вимкнути можливість клікати по полю
    public void SetInteractable(bool value)
    {
        foreach (var btn in cells)
            if (btn != null) btn.interactable = value;
    }
}