using UnityEngine;

public class BossRoomDoor : MonoBehaviour
{
    [Header("Entrance Door (Starts Open, Closes on Entry)")]
    [SerializeField] private Animator entranceDoorAnimator;

    [Header("Exit Door (Starts Closed, Opens on Boss Death)")]
    [SerializeField] private Animator exitDoorAnimator;

    [Header("Audio")]
    [SerializeField] private AudioSource doorAudio;

    private bool hasTriggered = false;

    private void Start()
    {
        // Force the exit door to start closed when the level loads
        if (exitDoorAnimator != null)
            exitDoorAnimator.SetBool("IsClosed", true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!hasTriggered && other.CompareTag("Player"))
        {
            hasTriggered = true;
            if (entranceDoorAnimator != null)
                entranceDoorAnimator.SetBool("IsClosed", true);

            if (doorAudio != null)
                doorAudio.Play();
        }
    }

    // Your teammate calls this single method when Boss HP <= 0
    public void UnlockDoor()
    {
        if (entranceDoorAnimator != null)
            entranceDoorAnimator.SetBool("IsClosed", false);

        if (exitDoorAnimator != null)
            exitDoorAnimator.SetBool("IsClosed", false);

        if (doorAudio != null)
            doorAudio.Play();
    }
}