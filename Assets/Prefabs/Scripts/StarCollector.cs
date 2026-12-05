using TMPro;
using UnityEngine;

public class StarCollector : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI starAmount;

    private int starCount;

    /// <summary>
    /// Increases the counter when star is collected
    /// </summary>
    public void IncreaseStarCount()
    {
        starCount++;
        starAmount.text = starCount.ToString();
    }
}
