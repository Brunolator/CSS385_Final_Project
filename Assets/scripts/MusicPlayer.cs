using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
   static MusicPlayer player;

    public void Awake()
    {
        if(player != null)
        {
            // get rid of music player
            Destroy(gameObject);
            return;
        }
        player = this;
        DontDestroyOnLoad(gameObject);

        AudioSource source = GetComponent<AudioSource>();
        source.loop = true;
        source.Play();
    }
}
