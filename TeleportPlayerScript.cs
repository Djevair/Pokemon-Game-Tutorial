using UnityEngine;

public class TeleportPlayerScript : MonoBehaviour
{
    public Transform player; // Assign XR Rig or Player object in Inspector
    public Vector3[] teleportPositions; // List of teleport positions

    // Function to teleport to a specific index
    public void TeleportTo(int index)
    {
        if (player != null && index >= 0 && index < teleportPositions.Length)
        {
            player.position = teleportPositions[index];
            Debug.Log("Teleported to position: " + teleportPositions[index]);
        }
        else
        {
            Debug.LogWarning("Invalid teleport index or player not assigned!");
        }
    }
}
