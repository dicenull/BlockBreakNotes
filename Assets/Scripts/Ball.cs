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
            LaunchRandomUpper();
        }

        var mouse = Mouse.current;
        if (mouse.leftButton.wasPressedThisFrame)
        {
            var pos = mouse.position;
            Debug.Log("x:" + pos.x + "    y:" + pos.y);

            // 半径内にボールがあれば、180度反転させる
            var worldPos = Camera.main.ScreenToWorldPoint(new Vector3(pos.x.ReadValue(), pos.y.ReadValue(), 0));
            var ballPos = transform.position;
            var distance = Vector3.Distance(new Vector3(worldPos.x, worldPos.y, 0), new Vector3(ballPos.x, ballPos.y, 0));
            if (distance <= 1.0f)
            {
                LaunchRandomUpper();
            }
        }
    }

    void LaunchRandomUpper()
    {
        var x = Random.Range(-1.0f, 1.0f);
        var direction = new Vector3(x, 1, 0).normalized;
        var speed = 10f;
        GetComponent<Rigidbody>().linearVelocity = direction * speed;
    }
}
