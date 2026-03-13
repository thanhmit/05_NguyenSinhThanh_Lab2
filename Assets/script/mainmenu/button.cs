using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Tên scene
    private string sceneMainMenu = "MainMenu";
    private string sceneLevel = "Level";
    private string sceneIntroduction = "Introduction";
    private string sceneAboutUs = "AboutUs";
    private string sceneLevel1 = "Level1";
    private string sceneLevel2 = "Level2";
    private string sceneLevel3 = "Level3";

    // Hàm này gắn vào OnClick của Button Play
    public void OnButtonPressed()
    {
        SceneManager.LoadScene(sceneLevel);
    }
    public void OnButtonIntroduction()
    {
        SceneManager.LoadScene(sceneIntroduction);
    }
    public void OnButtonAboutUs()
    {
        SceneManager.LoadScene(sceneAboutUs);
    }
    public void OnPlayButtonPressed()
    {
        SceneManager.LoadScene(sceneLevel);
    }
    public void OnPlayButton1()
    {
        SceneManager.LoadScene(sceneLevel1);
    }
    public void OnPlayButton2()
    {
        SceneManager.LoadScene(sceneLevel2);
    }
    public void OnPlayButton3()
    {
        SceneManager.LoadScene(sceneLevel3);
    }
    public void OnMainMenuButtonPressed()
    {
        SceneManager.LoadScene(sceneMainMenu);
    }
    public void OnOffButtonPressed(GameObject gameObject)
    {
        gameObject.SetActive(!gameObject.activeSelf);
    }
    // public void OnQuitButtonPressed()
    // {
    //     Application.Quit();
    // }
    public void OnQuitButtonPressed()
    {
        Application.Quit();
    }
}
