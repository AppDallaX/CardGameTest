using UnityEngine;

public class Sfx : MonoBehaviour
{
    public static Sfx instance;
    public AudioClip flip, match, mismatch, gameOver;
    AudioSource src;
    void Awake() 
    {
        instance = this;
        src = gameObject.AddComponent<AudioSource>(); 
    }
    public void PlaySound(AudioClip clip)
    {
        src.Stop();
        src.clip = clip;  
        src.Play();       
    }
    public void Flip() => PlaySound(flip);
    public void Match() => PlaySound(match);
    public void Mismatch() => PlaySound(mismatch);
    public void GameOver() => PlaySound(gameOver);
}