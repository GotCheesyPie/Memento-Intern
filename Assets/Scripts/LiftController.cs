using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LiftController : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        // Cek ke memori apakah pemain sudah tahu passwordnya
        if (LoopMemory.Instance.passwordKnown)
        {
            // Jika sudah tahu, berikan akses
            Debug.Log("LIFT: Password Benar. 'BEEP'. Pintu terbuka.");
        }
        else
        {
            // Jika belum tahu, tolak akses
            Debug.Log("LIFT: 'BEEP BOOP'. Pintu terkunci. Diperlukan password.");
        }
    }
}
