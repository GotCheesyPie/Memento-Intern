using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class RenoController : MonoBehaviour
{
    public Transform liftTarget;
    public Transform alarmTarget;
    private NavMeshAgent agent;
    public bool hasBeenDistracted = false;
    private bool isWalkingToLift = false;
    private float currentTime = 0;
    public float timeToWalk = 120f; // Menit ke-2
    public float nextTimeToWalk = 120f;
    private Animator anim;
    private AudioSource audioSource;
    public AudioClip clip;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        currentTime = TimeLoopManager.Instance.currentTime;
        // Cek apakah sudah waktunya berjalan dan belum dialihkan
        if (currentTime >= timeToWalk && !isWalkingToLift && !hasBeenDistracted)
        {
            isWalkingToLift = true;
            agent.SetDestination(liftTarget.position);
            Debug.Log("Reno mulai berjalan ke lift.");
            anim.SetBool("isWalking", true);
            audioSource.PlayOneShot(clip);
        }

        // if (agent.hasPath)
        // {
        //     Debug.Log("Remaining Distance: " + agent.remainingDistance);
        // }

        // Cek jika sudah sampai tujuan
        if (!agent.pathPending && agent.remainingDistance < 0.5f && agent.hasPath)
        {
            anim.SetBool("isWalking", false);
            agent.ResetPath();
            if (isWalkingToLift)
            {
                isWalkingToLift = false;
                PressRedButton();
            }
            else
            {
                hasBeenDistracted = false;
                Debug.Log("Reno melihat alarm dan ternyata tidak ada apapun. Distraksi hilang.");
            }
        }
    }

    void PressRedButton()
    {
        Debug.Log("Reno menekan tombol merah.");
        Debug.Log("INSIDEN TERJADI");
        TimeLoopManager.Instance.ResetLoop();
    }

    public void GetDistracted()
    {
        if (!isWalkingToLift) return; // Hanya bisa dialihkan jika sedang berjalan ke lift

        hasBeenDistracted = true;
        agent.ResetPath();
        agent.SetDestination(alarmTarget.position); // Pergi ke alarm
        timeToWalk += nextTimeToWalk; // 2 menit selanjutnya akan berjalan lagi
        isWalkingToLift = false;
        Debug.Log("Reno mendengar alarm dan berjalan menuju alarm.");
        Debug.Log("INSIDEN DICEGAH");
    }
}