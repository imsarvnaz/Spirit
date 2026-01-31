using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public TextMeshProUGUI TimeText;
    
    void Start()
    {
        Time.timeScale = 1;
    }

    void Update()
    {
        var timeToDisplay = PlayerPrefs.GetFloat("timer");

        var t0 = (int)timeToDisplay;
        var m = t0 / 60;
        var s = (t0 - m * 60);
        var ms = (int)((timeToDisplay - t0) * 100);

        TimeText.text = $"{m:00}:{s:00}:{ms:00}";

    }
    public void playBtn()
    {
        SceneManager.LoadScene(1);
    }
}
