using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject settingsPanel;
    void Start()
    {
        settingsPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGameButtonClicked()
    {
        SceneManager.LoadScene("HouseOutside");
    }

    public void SettingsButtonClicked()
    {
        settingsPanel.SetActive(true);
    }

    public void QuitGameButtonClicked()
    {
        print("Quitting!");
        Application.Quit();
    }

    public void CloseSettingsButtonClicked()
    {
        settingsPanel.SetActive(false);
    }
}
