using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    bool levelFinished = false;
    private const int lastLevel = 3;

    public void NextLevel()
    {
        if (levelFinished) return;
        levelFinished = true;

        int currentLevel = GetCurrentLevel();
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        // Desbloquea el siguiente solo si supera lo que ya tenía, sin pasar del último
        int newUnlocked = Mathf.Min(Mathf.Max(unlockedLevel, currentLevel + 1), lastLevel);
        PlayerPrefs.SetInt("UnlockedLevel", newUnlocked); // Unlock the next level
        PlayerPrefs.Save();
        // Reload the current scene
        if (currentLevel >= lastLevel) // If the player has completed the last level, go back to the main menu
        {
            SceneManager.LoadScene("MainMenu"); //TODO: Go to Win Scene
        } else
        {
            SceneManager.LoadScene($"Level{currentLevel + 1}"); // Load the next level
        }

    }
    int GetCurrentLevel()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        return int.Parse(sceneName.Replace("Level", ""));
    }

}
