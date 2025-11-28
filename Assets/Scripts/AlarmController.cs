using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlarmController : MonoBehaviour, IInteractable
{
    public RenoController reno;
    public AudioClip audioClip;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void Interact()
    {
        if (reno != null && !reno.hasBeenDistracted)
        {
            Debug.Log("Tombol alarm ditekan!");
            audioSource.volume = 0.5f;
            audioSource.PlayOneShot(audioClip);
            reno.GetDistracted();
        }
    }
}
