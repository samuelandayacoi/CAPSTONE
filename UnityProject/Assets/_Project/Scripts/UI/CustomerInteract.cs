using UnityEngine;

public class CustomerInteract : MonoBehaviour
{
    public void Interact()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCompleteSale(75);
            Debug.Log($"Served customer +75 PHP -> {GameManager.Instance.Money}");
            Destroy(gameObject); // next customer spawns
        }
    }
}
