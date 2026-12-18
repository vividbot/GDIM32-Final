using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScreenManager : MonoBehaviour
{

    private int CurrentSceneIndex = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        CurrentSceneIndex += 1;
    }

    // Update is called once per frame

    public void NextLevel()
    {
        SceneManager.LoadScene(CurrentSceneIndex);
    }
    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }
}
