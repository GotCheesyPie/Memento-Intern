using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimeLoopManager : MonoBehaviour
{
    public static TimeLoopManager Instance { get; private set; }
    public float currentTime = 0f;
    private readonly float loopDuration = 300f; //300 detik = 5 menit

    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    // Update is called once per frame
    void Update()
    {
        // Hitung waktu berjalan
        currentTime += Time.deltaTime;

        // Jika waktu habis, reset loop
        if (currentTime >= loopDuration)
        {
            Debug.Log("-- ROOM EXPLODED --");
            ResetLoop();
        }

        // Tombol reset manual
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetLoop();
        }
    }

    public void ResetLoop()
    {
        Debug.Log("--- LOOP RESET ---");
        // Me-reload scene aktif untuk memulai dari awal
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
