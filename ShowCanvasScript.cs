using UnityEngine;
using UnityEngine.InputSystem;

public class ShowCanvasScript : MonoBehaviour
{
    public GameObject canvasToShow; // Assign your canvas here
    public Transform playerCamera; // Assign the player's camera (usually the Main Camera in the XR Rig)
    public float distanceFromPlayer = 2.0f; // Distance in front of the player
    public float heightOffset = 1.0f; // Height offset to make the canvas appear higher
    public Vector3 positionOffset = Vector3.zero; // Additional manual position offset

    private void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            PositionCanvasInFrontOfPlayer();
            canvasToShow.SetActive(!canvasToShow.activeSelf);
        }
    }

    private void PositionCanvasInFrontOfPlayer()
    {
        // Calculate the base position in front of the player
        Vector3 forward = playerCamera.forward;
        Vector3 newPosition = playerCamera.position + forward * distanceFromPlayer;
        newPosition.y += heightOffset; // Adjust the height

        // Apply additional manual offsets
        newPosition += positionOffset;

        // Update the canvas position and rotation to face the player
        canvasToShow.transform.position = newPosition;
        canvasToShow.transform.rotation = Quaternion.LookRotation(forward);
    }
}
