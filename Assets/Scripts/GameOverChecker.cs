using TMPro;
using UnityEngine;

public class GameOverChecker : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _endMessage;

    void OnCollisionEnter(Collision collision)
    {
        _endMessage.text = "GAME OVER!\nSpace to Restart";
        GameData.Instance.IsGameOver = true;
        Time.timeScale = 0f;
    }
}
