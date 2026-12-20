using UnityEngine;

public class FinishRotate : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(0, 2, 0, Space.World);
    }
}