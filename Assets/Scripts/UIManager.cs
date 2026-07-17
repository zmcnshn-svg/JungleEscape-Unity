using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI woodCounterText;
    [SerializeField] private GameObject craftNotificationText;

    public void UpdateWoodCounter(int currentWood, int requiredWood)
    {
        woodCounterText.text = "Wood: " + currentWood + "/" + requiredWood;
    }

    public void ShowCraftNotification()
    {
        craftNotificationText.SetActive(true);
    }
}