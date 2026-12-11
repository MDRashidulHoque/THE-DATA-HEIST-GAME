using UnityEngine;

public class CampaignMusic : MonoBehaviour
{
    public AudioClip clip;
    void Start()
    {
        // The earlier music scripts create their sources when a scene loads.
        foreach(var a in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
            if(a.loop && (a.name=="BackgroundMusic" || a.name=="Level 2 Music" || a.clip && a.clip.name=="Night_Market_Loop")){
                if(a.isPlaying){muted.Add(a);a.Pause();}
            }
        var music=gameObject.AddComponent<AudioSource>(); music.clip=clip;music.loop=true;music.volume=.42f;music.Play();
    }
    private readonly System.Collections.Generic.List<AudioSource> muted=new System.Collections.Generic.List<AudioSource>();
    void OnDestroy(){foreach(var a in muted)if(a)a.UnPause();}
}
