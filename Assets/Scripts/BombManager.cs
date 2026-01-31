using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class BombManager : MonoBehaviour
{
    public int maxBombs = 5;
    private int bombsLeft;

    private List<GameObject> objectsInZone = new List<GameObject>();

    public Button bombButton;
    private TMP_Text bombText;

    void Start()
    {
        bombsLeft = maxBombs;

        if (bombButton != null)
            bombText = bombButton.GetComponentInChildren<TMP_Text>();
        UpdateUI();
    }

    public void UseBomb()
    {
        if (bombsLeft <= 0) return;

        bombsLeft--;

        // نابود کردن همه آبجکت‌ها داخل لیست
        for (int i = objectsInZone.Count - 1; i >= 0; i--)
        {
            if (objectsInZone[i] != null)
                Destroy(objectsInZone[i]);
            objectsInZone.RemoveAt(i);
        }

        UpdateUI();

        Debug.Log("Bomb used! Bombs left: " + bombsLeft);
    }

    private void UpdateUI()
    {
        if (bombText != null)
            bombText.text = bombsLeft.ToString();

        if (bombButton != null)
            bombButton.interactable = bombsLeft > 0;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("stone") || other.CompareTag("directional"))
        {
            if (!objectsInZone.Contains(other.gameObject))
                objectsInZone.Add(other.gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (objectsInZone.Contains(other.gameObject))
            objectsInZone.Remove(other.gameObject);
    }
}
