using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Button ButtonPlay;
    private void Start()
    {
        ButtonPlay.onClick.AddListener(OnPlayButtonClicked);
    }

    public void OnPlayButtonClicked()
    {
        
        SceneManager.LoadScene("Battle");
        
    }
}