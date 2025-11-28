using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WatchController : MonoBehaviour, IInteractable
{
    void Start()
    {
        if (LoopMemory.Instance.watchReturned)
        {
            gameObject.SetActive(false);
        }
    }

    public void Interact()
    {
        // Cari script PlayerInteraction dan set bahwa dia sudah punya jam
        FindObjectOfType<PlayerInteraction>().hasWatch = true;
        Debug.Log("Jam tangan ditemukan!");
        gameObject.SetActive(false); // Sembunyikan jam setelah diambil
    }
}
