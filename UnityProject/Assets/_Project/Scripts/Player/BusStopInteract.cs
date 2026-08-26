using UnityEngine;

/// <summary>
/// BusStop: Pay 50 PHP + teleport 15 mins to destination.
/// </summary>
public class BusStopInteract : MonoBehaviour
{
    public Transform destination; // e.g., School
    public string prompt = "[E] TAKE BUS - 50 PHP (Teleport 15m EARLY vs Walk 45m LATE)";
    void OnDrawGizmos() { Gizmos.color = Color.yellow; Gizmos.DrawWireCube(transform.position, Vector3.one); }
    public void Interact(FirstPersonController player)
    {
        if (TransportManager.Instance == null) return;
        bool success = TransportManager.Instance.TryTakeBus(player.transform, destination, player.transform);
        if (!success)
        {
            Debug.Log("Bus failed - not enough money, walk instead");
        }
    }
}
