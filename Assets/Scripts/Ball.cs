using UnityEngine;
using UnityEngine.InputSystem;

public class Ball : MonoBehaviour
{

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard[Key.Space].isPressed && !GameData.Instance.IsLaunched)
        {
            GameData.Instance.IsLaunched = true;
            GameData.Instance.StartTime = Time.time;

            // 上方向ランダムに発射
            var x = Random.Range(-1.0f, 1.0f);
            var direction = new Vector3(x, 1, 0).normalized;
            var speed = 10f;
            GetComponent<Rigidbody>().linearVelocity = direction * speed;
        }
    }
}
