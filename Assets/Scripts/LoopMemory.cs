using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoopMemory : MonoBehaviour
{
    public static LoopMemory Instance { get; private set; }

    // --- Memory Flags ---
    public bool watchReturned = false;
    public bool passwordKnown = false;
    public string liftPassword = "102938";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
