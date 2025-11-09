using TMPro;
using UnityEngine;

public class UIViewer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timeText;

    void Update()
    {
        var startTime = GameData.Instance.StartTime;
        var isLaunched = GameData.Instance.IsLaunched;
        if (isLaunched)
        {
            var elapsed = Time.time - startTime;
            timeText.text = $"{elapsed:F2}s";
        }

    }
}
