using UnityEngine;
using UnityEngine.InputSystem;

public class Ball : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard[Key.Space].isPressed)
        {
            // 上方向ランダムに発射
            var x = Random.Range(-1.0f, 1.0f);
            var direction = new Vector3(x, 1, 0).normalized;
            var speed = 10f;
            // GetComponent<Rigidbody>().AddForce(direction * speed, ForceMode.VelocityChange);
            GetComponent<Rigidbody>().linearVelocity = direction * speed;
        }
    }
}
