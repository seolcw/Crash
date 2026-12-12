using UnityEngine;
using UnityEngine.SceneManagement;

public class Scenemanagerscript : MonoBehaviour
{
    public GameObject startButton;
    public GameObject quitButton;

    
    public void MoveToCarSelectScene()
    {
        SceneManager.LoadScene("CarSelectScene");
    }

    public void QuitGame()
    {
        Debug.Log("게임 종료");
        Application.Quit();
    }
}
