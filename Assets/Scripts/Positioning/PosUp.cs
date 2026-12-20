using UnityEngine;
using UnityEngine.UI;

public class PosUp : MonoBehaviour
{
    public GameObject positionDisplay;

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("CarPos"))
        {
            positionDisplay.GetComponent<Text>().text = "1st Pos";
        }
    }
}