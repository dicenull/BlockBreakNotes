using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard.spaceKey.wasPressedThisFrame && GameData.Instance.IsGameOver)
        {
            var data = GameData.Instance;
            data.IsLaunched = false;
            data.IsGameOver = false;
            data.StartTime = 0f;
            Time.timeScale = 1f;

            SceneManager.LoadScene("SampleScene");
        }
    }
}
