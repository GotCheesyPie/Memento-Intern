using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClaraController : MonoBehaviour, IInteractable
{
    private bool isFriendly = false;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        // Cek memory dari loop sebelumnya
        if (LoopMemory.Instance.watchReturned)
        {
            isFriendly = true;
        }
    }

    public void Interact()
    {
        PlayerInteraction player = FindObjectOfType<PlayerInteraction>();
        anim.SetTrigger("Talks");

        if (isFriendly)
        {
            Debug.Log("Clara: Halo lagi! Terima kasih soal jamnya. Passwordnya adalah '" + LoopMemory.Instance.liftPassword + "'.");
            LoopMemory.Instance.passwordKnown = true;
        }
        else
        {
            if (player.hasWatch)
            {
                // Pemain membawa jam, interaksi ini akan mengubah Clara menjadi ramah
                player.hasWatch = false; // Jam sudah diberikan
                LoopMemory.Instance.watchReturned = true; // Simpan ke memori permanen
                isFriendly = true; // Langsung jadi ramah di loop ini juga
                Debug.Log("Clara: Oh, ini jam tanganku! Terima kasih banyak! Bicaralah padaku lagi di loop berikutnya.");
                GetComponent<CapsuleCollider>().enabled = false;
            }
            else
            {
                // Interaksi pertama kali tanpa jam
                Debug.Log("Clara: Maaf, aku sedang tidak ingin bicara. Aku kehilangan sesuatu yang penting.");
            }
        }
    }
}