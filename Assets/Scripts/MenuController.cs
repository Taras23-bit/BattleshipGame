using UnityEngine;
using UnityEngine.SceneManagement;

// Контролер головного меню: старт гри та вихід
public class MenuController : MonoBehaviour
{
    // Натискання кнопки "Грати" -> перехід до розстановки кораблів
    public void OnPlayButton()
    {
        GameData.Reset();              // готуємо чисті поля для нової партії
        SceneManager.LoadScene("SetupShips");
    }

    // Натискання кнопки "Вихід"
    public void OnQuitButton()
    {
        Application.Quit();            // у білді закриває гру
        Debug.Log("Quit");            // у редакторі просто пише в Console
    }
}