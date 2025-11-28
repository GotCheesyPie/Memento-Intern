using System.Collections;
using System.Collections.Generic;
using UnityEngine;
 
[RequireComponent(typeof(AudioSource))]
public class RealTimeClock : MonoBehaviour {
 
    public GameObject secondArm;
    public GameObject minuteArm;
    public GameObject hourArm;
    float lastSecond = -1;
    float lastMinute = -1;
    float lastHour = -1;
 
    private AudioSource audioSource;
    public AudioClip audioClip;
 
    // Use this for initialization
    void Start ()
    {
        audioSource = GetComponent<AudioSource>();
    }
    
    // Update is called once per frame
    void Update ()
    {
        UpdateSecondArm();
        UpdateMinuteArm();
        UpdateHourArm();
    }
 
    void UpdateSecondArm()
    {
        if (lastSecond != System.DateTime.Now.Second || lastSecond == -1) 
        {
            if (lastSecond != -1)
            {
                audioSource.volume = 0.2f;
                audioSource.PlayOneShot(audioClip);
            }
            secondArm.transform.localRotation = Quaternion.Euler(-(System.DateTime.Now.Second / 60f) * 360f - 90, 0, 0);
            lastSecond = System.DateTime.Now.Second;
 
        }
    }
 
    void UpdateMinuteArm()
    {
        if (lastMinute != System.DateTime.Now.Minute || lastMinute == -1)
        {
            minuteArm.transform.localRotation = Quaternion.Euler(-(System.DateTime.Now.Minute / 60f) * 360f - 90, 0, 0);
            lastMinute = System.DateTime.Now.Minute;
        }
    }
 
    void UpdateHourArm()
    {
        if (lastHour != System.DateTime.Now.Hour || lastHour == -1)
        {
            hourArm.transform.localRotation = Quaternion.Euler(-(System.DateTime.Now.Hour / 24f) * 360f + 30, 0, 0);
            lastHour = System.DateTime.Now.Hour;
        }
    }
}