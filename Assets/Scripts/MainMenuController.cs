using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPenal;
    [SerializeField] private GameObject levelSelectedPenal;

   
    public void PlayGame()
    {
        SceneManager.LoadScene(1);

    }

    public void QuitGame(){
        Application.Quit();
        Debug.Log("Quit Game");
    }

    public void OpenLevelSelect()
    {
        mainMenuPenal.SetActive(false);
        levelSelectedPenal.SetActive(true);
    }
    public void CloseLevelSelect()
    {
        mainMenuPenal.SetActive(true);
        levelSelectedPenal.SetActive(false);
    }


    public void loadLevelSelected(int levelIndex)
    {
        
        SceneManager.LoadScene(levelIndex);
    }


}
