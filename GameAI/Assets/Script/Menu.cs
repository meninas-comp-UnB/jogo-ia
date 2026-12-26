using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{

    public void GoToPhase1()
    {
        SceneManager.LoadScene("Phase_1");
    }

    public void GoToTemporary()
    {
        SceneManager.LoadScene("Temporary");
    }


    public void GoToOptions()
    {
        SceneManager.LoadScene("Options");
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MenuV2");
    }

    public void GoToLobby()
    {
        SceneManager.LoadScene("Lobby");
    }

    public void GoToCreators()
    {
        SceneManager.LoadScene("Creators");
    }

    public void GoToAdvisor()
    {
        SceneManager.LoadScene("Advisor");
    }


    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Saiu do jogo");
    }

    public void GoToTutorial()
    {
        SceneManager.LoadScene("Tutorial");
    }

    public void GoToAboutGame()
    {
        SceneManager.LoadScene("AboutGame");
    }
}