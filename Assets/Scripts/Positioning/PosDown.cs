using UnityEngine;
using UnityEngine.UI;

public class PosDown : MonoBehaviour
{
    public GameObject positionDisplay;

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("CarPos"))
        {
            positionDisplay.GetComponent<Text>().text = "2nd Pos";
        }
    }
}