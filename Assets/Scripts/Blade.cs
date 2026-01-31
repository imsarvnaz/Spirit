using UnityEngine;
using TMPro;
using System.Collections;

public class Blade : MonoBehaviour
{
    public float minSpeed = 0.01f;
    public float radius = 0.5f;
    public float dotThreshold = 0.7f;
    private TrailRenderer trail;
    public TMP_Text comboText;
    public float comboShowTime = 0.6f;

    Camera cam;
    Plane plane;

    Vector3 lastPos;
    Vector3 currentPos;
    bool slicing;

    float comboTimer;

    void Awake()
    {
        cam = Camera.main;
        plane = new Plane(Vector3.forward, Vector3.zero);

        trail = GetComponentInChildren<TrailRenderer>();

        if (comboText != null)
            comboText.gameObject.SetActive(false);
    }


    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            BeginSlice();

        else if (Input.GetMouseButtonUp(0))
            StopSlice();

        else if (slicing)
            ContinueSlice();

        if (comboText != null && comboText.gameObject.activeSelf)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0f)
                comboText.gameObject.SetActive(false);
        }
    }

    void BeginSlice()
    {
        currentPos = lastPos = GetWorldPos();
        transform.position = currentPos;
        slicing = true;

        if (trail != null)
            StartCoroutine(ResetTrail());
    }

    void StopSlice()
    {
        slicing = false;

        if (trail != null)
            trail.enabled = false;
    }

    IEnumerator ResetTrail()
    {
        trail.enabled = false;  //قطع اتصال
        trail.Clear();

        yield return null;

        trail.enabled = true;  //شروع Trail جدید
    }

    void ContinueSlice()
    {
        lastPos = currentPos;
        currentPos = GetWorldPos();
        transform.position = currentPos;

        float speed = Vector3.Distance(lastPos, currentPos) / Time.deltaTime;
        if (speed < minSpeed) return;

        Vector3 sliceDir = currentPos - lastPos;
        sliceDir.z = 0f;
        sliceDir.Normalize();

        Collider[] hits = Physics.OverlapSphere(currentPos, radius);

        int slicedCount = 0;

        foreach (Collider col in hits)
        {
            DirectionalSlice ds = col.GetComponent<DirectionalSlice>();
            if (ds)
            {
                // ✅ فقط برش درست شمارش می‌شود
                if(ds.HandleSlice(sliceDir))
                    slicedCount++;
                continue;
            }

            if (col.CompareTag("stone"))
            {
                StoneSplitter splitter = col.GetComponent<StoneSplitter>();
                if (splitter != null)
                {
                    splitter.Split(sliceDir);
                }
                continue;
            }

            if (col.CompareTag("safe"))
            {
                Safe safe = col.GetComponent<Safe>();
                if (safe != null)
                {
                    safe.OnSwiped();
                }
            }
        }

        if (slicedCount >= 2 && comboText != null)
        {
            comboText.gameObject.SetActive(true);
            comboText.text = slicedCount >= 2 ? "DoubleKill!" : "Multi Splash!";
            comboTimer = comboShowTime;

            // فراخوانی افکت لرزش
            StartCoroutine(ShakeText());
        }
    }

    Vector3 GetWorldPos()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (plane.Raycast(ray, out float enter))
            return ray.GetPoint(enter);

        return currentPos;
    }

    IEnumerator ShakeText()
    {
        Vector3 originalPosition = comboText.transform.localPosition;

        float shakeDuration = 0.5f; // مدت زمان لرزش 
        float shakeMagnitude = 10f; // شدت لرزش
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float xOffset = Random.Range(-shakeMagnitude, shakeMagnitude);
            float yOffset = Random.Range(-shakeMagnitude, shakeMagnitude);
            comboText.transform.localPosition = new Vector3(originalPosition.x + xOffset, originalPosition.y + yOffset, originalPosition.z);
            
            elapsed += Time.deltaTime;
            yield return null;
        }

        comboText.transform.localPosition = originalPosition; // بازگشت به موقعیت اصلی
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
