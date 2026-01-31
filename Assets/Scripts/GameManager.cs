using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int maxHealth = 20;
    public int currentHealth;
    public Slider healthSlider;
    public static GameManager instance;
    public GameObject gameOverScreen;
    public bool gameOver;

    public TextMeshProUGUI TimeText;
    public float timer; //تایمر واقعی

    void Start()
    {
        currentHealth = maxHealth;
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    void Awake()
    {
        instance = this;
    }

    public void ChangeHealth(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        if (currentHealth <= 0)
        {
            Time.timeScale = 0.5f;
            gameOver = true;
            StartCoroutine(setGameOver());
        }
    }

    public void Heal(int amount)
    {
        ChangeHealth(amount);
    }
    public void TakeDamage(int amount)
    {
        ChangeHealth(-amount);
    }


    IEnumerator setGameOver()
    {
        yield return new WaitForSeconds(1);
        gameOverScreen.SetActive(true);
        Time.timeScale = 0;
    }
    public void playAgainBtn()
    {
        SceneManager.LoadScene(1);
    }

    public void MainManuBtn()
    {
        SceneManager.LoadScene(0);
    }

    public void Update()
    {
        timer += Time.deltaTime;
        DisplayTime(timer);
    }

    private void DisplayTime(float timeToDisplay)
    {
        if (PlayerPrefs.GetFloat("timer") < timeToDisplay)
        {
            PlayerPrefs.SetFloat("timer", timeToDisplay);
        }
        var t0 = (int)timeToDisplay;
        var m = t0 / 60;
        var s = t0 - m * 60;
        var ms = (int)((timeToDisplay - t0) * 100);
        TimeText.text = $"{m:00}:{s:00}:{ms:00}";
    }
}