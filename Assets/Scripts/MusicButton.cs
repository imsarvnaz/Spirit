using UnityEngine;
using UnityEngine.UI;

public class MusicButton : MonoBehaviour
{
    public Sprite musicOnSprite;
    public Sprite musicOffSprite;

    private bool isPlaying = true;
    private Button button;
    private Image buttonImage;

    void Start()
    {
        button = GetComponent<Button>();
        buttonImage = GetComponent<Image>();

        if(button != null)
            button.onClick.AddListener(ToggleMusic);

        // اطمینان از اینکه تصویر اولیه درست است
        if(buttonImage != null)
            buttonImage.sprite = musicOnSprite;
    }

    void ToggleMusic()
    {
        if(Spawner.backgroundAudioSource == null) return;

        if(isPlaying)
        {
            Spawner.backgroundAudioSource.Pause();
            if(buttonImage != null) buttonImage.sprite = musicOffSprite;
        }
        else
        {
            Spawner.backgroundAudioSource.Play();
            if(buttonImage != null) buttonImage.sprite = musicOnSprite;
        }

        isPlaying = !isPlaying;
    }
}