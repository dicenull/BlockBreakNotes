using UnityEngine;
using UnityEngine.InputSystem;

public class Ball : MonoBehaviour
{
    bool isLaunched = false;
    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard[Key.Space].isPressed && !isLaunched)
        {
            isLaunched = true;

            // 上方向ランダムに発射
            var x = Random.Range(-1.0f, 1.0f);
            var direction = new Vector3(x, 1, 0).normalized;
            var speed = 10f;
            GetComponent<Rigidbody>().linearVelocity = direction * speed;
        }
    }
}
