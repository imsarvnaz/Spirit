using UnityEngine;
using System.Collections.Generic;

public class Spawner : MonoBehaviour
{
    public GameObject[] prefabs;
    public float spawnInterval = 2f;
    public float speed = 1.2f;
    public int maxCountPerSide = 5;
    public float checkRadius = 5.5f;
    public float lifetime = 3f;

    public float spawnYMin = -4f;
    public float spawnYMax = 4f;
    public float spawnXLeft = -10f;
    public float spawnXRight = 10f;

    private Vector3 center;
    private float timer = 0f;

    public AudioClip backgroundSound;

    private List<GameObject> spawnedObjects = new List<GameObject>();

    void Start()
    {
        Time.timeScale = 1;
        PlaySound(backgroundSound);
        center = new Vector3(0f, transform.position.y, transform.position.z);
    }

    void Update()
    {
        // حرکت تمام Prefabها به سمت مرکز (بدون تغییر Z)
        for (int i = spawnedObjects.Count - 1; i >= 0; i--)
        {
            if (spawnedObjects[i] == null)
            {
                spawnedObjects.RemoveAt(i);
                continue;
            }

            GameObject obj = spawnedObjects[i];
            Vector3 fixedCenter = new Vector3(center.x, center.y, obj.transform.position.z);

            obj.transform.position = Vector3.MoveTowards(
                obj.transform.position,
                fixedCenter,
                speed * Time.deltaTime
            );
        }

        // زمان اسپان
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            int leftCount = Random.Range(1, maxCountPerSide + 1);
            int rightCount = Random.Range(1, maxCountPerSide + 1);

            SpawnPrefabsSide(true, leftCount);
            SpawnPrefabsSide(false, rightCount);

            timer = 0f;
        }
    }

    void SpawnPrefabsSide(bool fromLeft, int count)
    {
        int spawned = 0;
        int attempts = 0;

        while (spawned < count && attempts < 20)
        {
            attempts++;

            GameObject prefabToSpawn = prefabs[Random.Range(0, prefabs.Length)];

            float xPos = fromLeft ? spawnXLeft : spawnXRight;
            float yPos = Random.Range(spawnYMin, spawnYMax);

            float prefabZ = prefabToSpawn.transform.position.z;

            Vector3 spawnPos = new Vector3(xPos, yPos, prefabZ);

            if (!Physics.CheckSphere(spawnPos, checkRadius, ~0, QueryTriggerInteraction.Collide))
            {
                GameObject obj = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);

                Rigidbody rb = obj.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = true;
                    rb.useGravity = false;
                }

                spawnedObjects.Add(obj);

                Destroy(obj, lifetime);
                spawned++;
            }
        }
    }
    public static AudioSource backgroundAudioSource;
    private void PlaySound(AudioClip clip)
    {
        if (!clip) return;

        GameObject audioObj = new GameObject("BackgroundSound");
        AudioSource src = audioObj.AddComponent<AudioSource>();
        src.clip = clip;
        src.spatialBlend = 0f;
        src.loop = true;
        src.Play();

        backgroundAudioSource = src;
    }
}