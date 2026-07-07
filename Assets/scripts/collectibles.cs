using UnityEngine;
using UnityEngine.UI;
public class Collectibles : MonoBehaviour
{
    [Header("UI Reference")]
    [Tooltip("Drag your top-left UI Text element here")]
    public Text fuelText;

    [Header("Fuel Settings")]
    [Tooltip("How much % each collectible adds")]
    public int incrementAmount = 20;

    [Tooltip("Text shown once fuel hits 100%")]
    public string completedMessage = "COMPLETED FUEL";

    private int fuelPercent = 0;
    private const int maxFuel = 100;

    void Start()
    {
        fuelPercent = 0;
        UpdateFuelUI();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectibles"))
        {
            CollectItem(other.gameObject);
        }
    }

    void CollectItem(GameObject item)
    {
        fuelPercent += incrementAmount;

        if (fuelPercent > maxFuel)
            fuelPercent = maxFuel;

        UpdateFuelUI();

        Destroy(item);
    }

    void UpdateFuelUI()
    {
        if (fuelText == null) return;

        if (fuelPercent >= maxFuel)
        {
            fuelText.text = maxFuel + "%\n" + completedMessage;
        }
        else
        {
            fuelText.text = fuelPercent + "%";
        }
    }
}