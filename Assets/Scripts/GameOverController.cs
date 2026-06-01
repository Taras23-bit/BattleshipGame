using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Сцена завершення: показує переможця і статистику, дає почати знову
public class GameOverController : MonoBehaviour
{
    public TextMeshProUGUI resultText;   // "Переміг гравець X"
    public TextMeshProUGUI statsText;    // кількість ходів

    void Start()
    {
        if (resultText != null)
            resultText.text = $"Переміг гравець {GameData.winner}!";

        if (statsText != null)
            statsText.text = $"Всього ходів за партію: {GameData.totalMoves}";
    }

    // Кнопка "Нова гра" -> розстановка спочатку
    public void OnNewGameButton()
    {
        GameData.Reset();
        SceneManager.LoadScene("SetupShips");
    }

    // Кнопка "Головне меню"
    public void OnMenuButton()
    {
        SceneManager.LoadScene("Menu");
    }
}