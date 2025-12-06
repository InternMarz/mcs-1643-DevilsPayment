using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PlayMusicOnTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    [Tooltip("Tag of the player object that will trigger the music.")]
    public string playerTag = "Player";

    [Tooltip("Play this soundtrack when the player passes through.")]
    public AudioClip soundtrack;

    [Tooltip("If true, the soundtrack will only play the first time the player enters.")]
    public bool playOnce = true;

    [Header("Audio Source")]
    [Tooltip("Optional: AudioSource used to play the soundtrack. If left empty, one will be added automatically.")]
    public AudioSource audioSource;

    private bool hasPlayed = false;

    private void Awake()
    {
        // Make sure this collider is set as a trigger
        Collider col = GetComponent<Collider>();
        if (col != null && !col.isTrigger)
        {
            col.isTrigger = true;
        }

        // If no AudioSource is assigned, try to find or create one on this object
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        // We want this source to be used for music-style playback
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag))
            return;

        if (playOnce && hasPlayed)
            return;

        PlaySoundtrack();
    }

    // 2D version, if you’re using 2D physics instead:
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        if (playOnce && hasPlayed)
            return;

        PlaySoundtrack();
    }

    private void PlaySoundtrack()
    {
        if (soundtrack == null || audioSource == null)
            return;

        hasPlayed = true;

        audioSource.clip = soundtrack;
        audioSource.Play();
    }
}
