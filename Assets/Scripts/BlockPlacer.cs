using TMPro;
using UnityEngine;

public class BlockPlacer : MonoBehaviour
{
    [SerializeField] private GameObject _block;
    [SerializeField] private TextMeshProUGUI _endMessage;

    void Awake()
    {
        for (var i = 0; i < 8; i++)
        {
            for (var j = 0; j < 5; j++)
            {
                var x = i * 3;
                var y = j * 1;
                var p = new Vector3(x, y, 0) + transform.position;

                var block = Instantiate(Resources.Load<GameObject>("Block"), p, Quaternion.identity);
                block.transform.parent = transform;
            }
        }
    }

    void Update()
    {
        // 雑判定
        var list = GetComponentsInChildren<Block>();
        if (list.Length == 0)
        {
            _endMessage.text = "GAME CLEAR!\nSpace to Restart";
            GameData.Instance.IsGameOver = true;
            Time.timeScale = 0f;
        }
    }
}
