using UnityEngine;
using System.Collections.Generic;

public class DangerZone : MonoBehaviour
{
    public static DangerZone Instance;

    public List<GameObject> objectsInZone = new List<GameObject>();

    void Awake()
    {
        Instance = this;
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

    public void ClearZone()
    {
        foreach (GameObject obj in objectsInZone)
        {
            if (obj != null)
                Destroy(obj);
        }

        objectsInZone.Clear();
    }
}
