using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : MonoBehaviour, IInteractable
{
    public Animator anim;
    bool doorOpen = false;
    public void Interact()
    {
        if (!doorOpen)
        {
            doorOpen = true;
            anim.SetBool("doorOpen", true);
        }
        else
        {
            doorOpen = false;
            anim.SetBool("doorOpen", false);
        }
    }
}
