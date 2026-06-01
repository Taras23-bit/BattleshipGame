using System.Collections.Generic;
using UnityEngine;

public enum CellState { Empty, Ship, Hit, Miss }

public class Board
{
    public const int SIZE = 10;

    // Класичний флот: довжина -> кількість. 1×4, 2×3, 3×2, 4×1
    public static readonly Dictionary<int, int> Fleet = new Dictionary<int, int>
    {
        { 4, 1 }, // один чотирипалубний
        { 3, 2 }, // два трипалубні
        { 2, 3 }, // три двопалубні
        { 1, 4 }  // чотири однопалубні
    };

    public CellState[,] grid = new CellState[SIZE, SIZE];
    public List<Ship> ships = new List<Ship>();

    public Board()
    {
        Clear();
    }

    public void Clear()
    {
        ships.Clear();
        for (int x = 0; x < SIZE; x++)
            for (int y = 0; y < SIZE; y++)
                grid[x, y] = CellState.Empty;
    }

    static bool InBounds(int x, int y) => x >= 0 && x < SIZE && y >= 0 && y < SIZE;

    // Чи можна поставити корабель довжини size від (x,y).
    // horizontal=true -> вздовж осі X. Перевіряє межі, накладання й ДОТИК.
    public bool CanPlace(int x, int y, int size, bool horizontal)
    {
        for (int i = 0; i < size; i++)
        {
            int cx = horizontal ? x + i : x;
            int cy = horizontal ? y : y + i;

            if (!InBounds(cx, cy)) return false;

            // перевіряємо саму клітинку + 8 сусідів (заборона дотику)
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                {
                    int nx = cx + dx, ny = cy + dy;
                    if (InBounds(nx, ny) && grid[nx, ny] == CellState.Ship)
                        return false;
                }
        }
        return true;
    }

    // Поставити корабель (перед викликом перевір CanPlace)
    public Ship PlaceShip(int x, int y, int size, bool horizontal)
    {
        Ship ship = new Ship(size);
        for (int i = 0; i < size; i++)
        {
            int cx = horizontal ? x + i : x;
            int cy = horizontal ? y : y + i;
            grid[cx, cy] = CellState.Ship;
            ship.cells.Add(new Vector2Int(cx, cy));
        }
        ships.Add(ship);
        return ship;
    }

    // Постріл по клітинці. Повертає результат для UI/логіки.
    public ShotResult Shoot(int x, int y)
    {
        if (!InBounds(x, y)) return new ShotResult { valid = false };

        CellState s = grid[x, y];
        if (s == CellState.Hit || s == CellState.Miss)
            return new ShotResult { valid = false, alreadyShot = true };

        if (s == CellState.Ship)
        {
            grid[x, y] = CellState.Hit;
            Ship hitShip = null;
            foreach (var ship in ships)
                if (ship.RegisterHit(new Vector2Int(x, y))) { hitShip = ship; break; }

            return new ShotResult
            {
                valid = true,
                hit = true,
                sunk = hitShip != null && hitShip.IsSunk,
                ship = hitShip
            };
        }
        else
        {
            grid[x, y] = CellState.Miss;
            return new ShotResult { valid = true, hit = false };
        }
    }

    // Усі кораблі потоплені -> поразка цього гравця
    public bool AllSunk()
    {
        if (ships.Count == 0) return false;
        foreach (var ship in ships)
            if (!ship.IsSunk) return false;
        return true;
    }

    // Кількість живих кораблів (для лічильника з Таблиці 1.2)
    public int AliveShipsCount()
    {
        int n = 0;
        foreach (var ship in ships)
            if (!ship.IsSunk) n++;
        return n;
    }
}

public struct ShotResult
{
    public bool valid;        // постріл зараховано (клітинка була вільна)
    public bool alreadyShot;  // в цю клітинку вже стріляли
    public bool hit;          // влучання
    public bool sunk;         // корабель потоплено цим пострілом
    public Ship ship;         // який корабель влучено (якщо hit)
}