using UnityEngine;

public class Safe : MonoBehaviour
{
    private Vector3 startPos;
    private float swipeThreshold = 0.05f; // حساسیت بالا
    private bool pointerDown = false;

    void OnMouseDown()
    {
        pointerDown = true;
        startPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        startPos.z = 0;
    }
    void OnMouseUp()
    {
        if (!pointerDown) return;
        pointerDown = false;

        Vector3 endPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        endPos.z = 0;

        float distance = Vector3.Distance(startPos, endPos);

        if (distance < swipeThreshold)
        {
            GameManager.instance.Heal(1); // TAP → جون اضافه
            Destroy(gameObject);
        }
        else
        {
            GameManager.instance.TakeDamage(1); // SWIPE → جون کم
            Destroy(gameObject);
        }
    }
    public void OnSwiped()
    {
        GameManager.instance.TakeDamage(1);
        Destroy(gameObject);
    }
}