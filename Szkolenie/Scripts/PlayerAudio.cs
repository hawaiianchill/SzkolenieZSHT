using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController playerController;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip footstepClip;
    [SerializeField] private AudioClip jumpClip;

    [Header("Footstep Settings")]
    [SerializeField] private float stepDistance = 1.8f; // testowo: 1.5–2.2
    [SerializeField] private float minMoveDistance = 0.001f;

    private AudioSource audioSource;
    private Vector3 lastPosition;
    private float distanceCounter;
    private bool wasJumping;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        lastPosition = transform.position;
    }

    void Update()
    {
        HandleFootsteps();
        HandleJumpSound();
    }

    void HandleFootsteps()
    {
        if (!playerController.IsGrounded)
        {
            lastPosition = transform.position;
            return;
        }

        Vector3 delta = transform.position - lastPosition;
        delta.y = 0f;

        float movedDistance = delta.magnitude;
        lastPosition = transform.position;

        if (movedDistance < minMoveDistance)
            return;

        distanceCounter += movedDistance;

        if (distanceCounter >= stepDistance)
        {
            audioSource.PlayOneShot(footstepClip);
            distanceCounter = 0f;
        }
    }

    void HandleJumpSound()
    {
        if (!wasJumping && playerController.IsJumping)
        {
            audioSource.PlayOneShot(jumpClip);
        }

        wasJumping = playerController.IsJumping;
    }
}