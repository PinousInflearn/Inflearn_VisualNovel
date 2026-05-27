using UnityEngine;
using UnityEngine.SceneManagement;

public class Warning : MonoBehaviour
{
    public void OnNextScene()
    {
        SceneManager.LoadScene("Intro");
    }

    public void OnQuit()
    {
        Application.Quit();
    }
}
