using UnityEngine;

public class AudioMaanager : MonoBehaviour
{
    [SerializeField] AudioClip ShootingClip;
    [SerializeField] [Range (0,1)] float shootingVolume = 1f;
    [SerializeField] AudioClip DamageClip;
    [SerializeField] AudioClip HitClip;
    [SerializeField] AudioClip OverClip;
    [SerializeField] [Range (0,1)] float Volume = 1f;




    static AudioMaanager instance;

    void Awake(){
        ManageAudioSingleton();
    }

    void ManageAudioSingleton()
    {
        if(instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

     void PlayClip(AudioClip clip, float volume)
    {
        if (clip!=null){
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
        }  
    }

    public void PlayShootingClip()
    {
        PlayClip(ShootingClip, Volume);
    }

    public void PlayDamageClip()
    {
        PlayClip(DamageClip, shootingVolume);
    }

     public void PlayHitClip()
    {
        PlayClip(HitClip, shootingVolume);
    }

     public void PlayOverClip()
    {
        PlayClip(OverClip, shootingVolume);
    }
}    