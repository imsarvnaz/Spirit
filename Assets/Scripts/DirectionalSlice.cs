using UnityEngine;

public class DirectionalSlice : MonoBehaviour
{
    public SliceDirection direction;
    public ParticleSystem particle;

    public AudioClip correctSliceSound;
    public AudioClip wrongSliceSound;

    public float correctThreshold = 0.7f;

    private bool sliced;

    public bool HandleSlice(Vector3 swipeDirection)
    {
        float dot = Vector3.Dot(swipeDirection.normalized, RequiredDirection);

        if (dot >= correctThreshold)
        {
            if (!sliced)
                DoCorrectSlice();
            return true; 
        }
        else
        {
            DoWrongSlice();
            return false; 
        }
    }


    public Vector3 RequiredDirection
    {
        get
        {
            switch (direction)
            {
                case SliceDirection.Up: return Vector3.up;
                case SliceDirection.Down: return Vector3.down;
                case SliceDirection.Left: return Vector3.left;
                case SliceDirection.Right: return Vector3.right;
            }
            return Vector3.zero;
        }
    }

    // برش درست
    private void DoCorrectSlice()
    {
        sliced = true;
        Debug.Log("Correct Slice");
        PlaySound(correctSliceSound);

        if (particle)
        {
            particle.transform.SetParent(null);
            particle.Play();
            Destroy(particle.gameObject, 2f);
        }

        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    // برش غلط
    private void DoWrongSlice()
    {
        Debug.Log("Wrong Slice");
        PlaySound(wrongSliceSound);
    }

    // پخش صدا
    private void PlaySound(AudioClip clip)
    {
        if (!clip) return;

        GameObject audioObj = new GameObject("SliceSound");
        AudioSource src = audioObj.AddComponent<AudioSource>();
        src.clip = clip;
        src.spatialBlend = 0f;
        src.Play();

        Destroy(audioObj, clip.length);
    }
}


public enum SliceDirection
{
    Up,
    Down,
    Left,
    Right
}
