using UnityEngine;

// Turns the player to face where the Cinemachine camera looks (left/right only),
// so walking forward always follows the view.
public class FaceCameraDirection : MonoBehaviour
{
    [SerializeField] private Transform cam; // the Main Camera

    void Start() => Cursor.lockState = CursorLockMode.Locked; // hide and lock the mouse

    void LateUpdate() => transform.rotation = Quaternion.Euler(0f, cam.eulerAngles.y, 0f);
}