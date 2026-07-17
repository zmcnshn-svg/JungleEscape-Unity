using UnityEngine;

public class WoodCollectible : MonoBehaviour
{
    [SerializeField] private CraftItem item;

    [Header("Audio")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private float pickupVolume = 0.7f;

    private InventoryManager _inventoryManager;

    private void Awake()
    {
        _inventoryManager = FindFirstObjectByType<InventoryManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (_inventoryManager == null)
        {
            Debug.LogWarning("InventoryManager could not be found!");
            return;
        }

        if (item == null)
        {
            Debug.LogWarning("Collected item is missing!");
            return;
        }

        _inventoryManager.AddItem(item);

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(
                pickupSound,
                transform.position,
                pickupVolume
            );
        }

        Destroy(gameObject);
    }
}