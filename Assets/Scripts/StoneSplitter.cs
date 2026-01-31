using UnityEngine;
using System.Collections;

public class StoneSplitter : MonoBehaviour
{
    public GameObject smallStonePrefab;
    public float scaleMultiplier = 0.66f;
    public float speedMultiplier = 1.2f;
    public float fallbackSpeed = 2f;
    public float spawnOffset = 0.2f;
    public float lifetime = 5f;
    public float stopDistance = 0.1f;

    [Header("Slice Immunity")]
    [SerializeField] float sliceImmunityTime = 0.8f; // چند ثانیه ایمن بعد از اسپاون
    bool canBeSliced = true;

    bool splitted;

    public void Split(Vector3 sliceDirection)
    {
        // 🔒 بررسی امکان برش
        if (!canBeSliced) return;

        // 🔴 اگر قبلاً Split شده → بار دوم → حذف
        if (splitted)
        {
            Destroy(gameObject);
            return;
        }

        // 🟢 بار اول
        splitted = true;

        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        Rigidbody Rb = GetComponent<Rigidbody>();
        Vector3 baseVelocity;

        if (Rb != null && Rb.velocity.magnitude > 0.1f)
        {
            baseVelocity = Rb.velocity;
        }
        else
        {
            Vector3 toCenter = (-transform.position).normalized;
            baseVelocity = toCenter * fallbackSpeed;
        }

        SpawnSmallStone(baseVelocity, Vector3.right);
        SpawnSmallStone(baseVelocity, Vector3.left);

        Destroy(gameObject);
    }

    void SpawnSmallStone(Vector3 baseVelocity, Vector3 offsetDir)
    {
        GameObject stone = Instantiate(
            smallStonePrefab,
            transform.position + offsetDir * spawnOffset,
            Quaternion.identity
        );

        stone.transform.localScale = transform.localScale * scaleMultiplier;

        // StoneSplitter جدید
        StoneSplitter splitter = stone.GetComponent<StoneSplitter>();
        if (splitter != null)
        {
            splitter.splitted = true;              // بار اول دیگه split نشه
            splitter.canBeSliced = false;          // 🔒 موقتاً ایمن
            splitter.Invoke(nameof(splitter.EnableSlice), sliceImmunityTime);
        }

        Collider col = stone.GetComponent<Collider>();
        if (col != null)
            col.enabled = true;

        Rigidbody rb = stone.GetComponent<Rigidbody>();
        if (rb == null)
            rb = stone.AddComponent<Rigidbody>();

        rb.isKinematic = false;
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.velocity = baseVelocity * speedMultiplier;

        StartCoroutine(StopWhenReachedCenter(rb));
        Destroy(stone, lifetime);
    }

    void EnableSlice()
    {
        canBeSliced = true;
    }

    System.Collections.IEnumerator StopWhenReachedCenter(Rigidbody rb)
    {
        while (rb != null)
        {
            if (Vector3.Distance(rb.position, Vector3.zero) <= stopDistance)
            {
                rb.velocity = Vector3.zero;
                rb.isKinematic = true;
                yield break;
            }
            yield return new WaitForFixedUpdate();
        }
    }
}
