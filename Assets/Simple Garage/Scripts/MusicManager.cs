using UnityEngine;

public class MusicManager : MonoBehaviour
{
    // only want one music manager at a time
    private static MusicManager instance;

    private AudioSource audioSource;

    private void Awake()
    {
        // if there's already one from a previous scene, remove this one
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
    }

}
