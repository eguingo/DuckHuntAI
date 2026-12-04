using Unity.VisualScripting;
using UnityEngine;

public class DogBehavior : MonoBehaviour
{
    public AudioClip BarkSound;
    public AudioClip IntroSound;
    public GameManager gm;
    void PlayIntro()
    {
        this.GetComponent<AudioSource>().PlayOneShot(IntroSound);
    }
    void PlayBark()
    {
        this.GetComponent<AudioSource>().PlayOneShot(BarkSound);
    }

    void CanRoundStart()
    {
        gm.isDogFinished = true;
    }
}
