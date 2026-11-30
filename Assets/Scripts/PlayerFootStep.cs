using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerFootsteps : MonoBehaviour
{
    [Header("Footstep Clips")]
    [SerializeField] private AudioClip[] footstepClips;
    [Range(0f, 1f)][SerializeField] private float volume = 0.6f;

    [Header("Timing & Speed")]
    [SerializeField] private float walkStepInterval = 0.5f;
    [SerializeField] private float sprintStepInterval = 0.32f;
    [SerializeField] private float sprintSpeedThreshold = 5.5f;
    [SerializeField] private float minMoveSpeed = 0.2f;

    private AudioSource audioSource;
    private CharacterController charController;
    private Rigidbody rb;
    private Vector3 lastPosition;
    private float stepTimer;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        charController = GetComponent<CharacterController>();
        rb = GetComponent<Rigidbody>();
        lastPosition = transform.position;
    }

    private void Update()
    {
        float horizontalSpeed = GetHorizontalSpeed();
        bool isGrounded = charController == null || charController.isGrounded;

        if (!isGrounded || horizontalSpeed < minMoveSpeed || footstepClips == null || footstepClips.Length == 0)
        {
            stepTimer = 0f;
            return;
        }

        float currentInterval = horizontalSpeed >= sprintSpeedThreshold ? sprintStepInterval : walkStepInterval;
        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            PlayRandomStep();
            stepTimer = currentInterval;
        }
    }

    private float GetHorizontalSpeed()
    {
        if (charController != null)
        {
            Vector3 vel = charController.velocity;
            return new Vector3(vel.x, 0f, vel.z).magnitude;
        }
        if (rb != null)
        {
            Vector3 vel = rb.linearVelocity;
            return new Vector3(vel.x, 0f, vel.z).magnitude;
        }

        // Запасной расчёт по смещению позиции
        Vector3 delta = transform.position - lastPosition;
        lastPosition = transform.position;
        return new Vector3(delta.x, 0f, delta.z).magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
    }

    private void PlayRandomStep()
    {
        AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
        if (clip == null) return;

        // Лёгкая вариация высоты тона (pitch), чтобы шаги не звучали как робот
        audioSource.pitch = Random.Range(0.92f, 1.08f);
        audioSource.PlayOneShot(clip, volume);
    }
}