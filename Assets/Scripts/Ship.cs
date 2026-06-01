using System.Collections.Generic;
using UnityEngine;

// Один корабель: які клітинки займає і які з них підбиті
[System.Serializable]
public class Ship
{
    public int size;                                              // довжина: 1..4
    public List<Vector2Int> cells = new List<Vector2Int>();       // координати клітинок
    public HashSet<Vector2Int> hits = new HashSet<Vector2Int>();  // підбиті клітинки

    public Ship(int size)
    {
        this.size = size;
    }

    // Корабель потоплений, коли всі його клітинки підбиті
    public bool IsSunk => cells.Count > 0 && hits.Count >= cells.Count;

    // Зареєструвати влучання; true якщо ця клітинка належить кораблю
    public bool RegisterHit(Vector2Int cell)
    {
        if (cells.Contains(cell))
        {
            hits.Add(cell);
            return true;
        }
        return false;
    }
}