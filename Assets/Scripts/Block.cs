using UnityEngine;

public class Block : MonoBehaviour
{

    void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }

}
