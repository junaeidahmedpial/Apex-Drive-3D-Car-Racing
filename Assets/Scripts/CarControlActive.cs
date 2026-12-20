using UnityEngine;
using UnityStandardAssets.Vehicles.Car;

public class CarControlActive : MonoBehaviour
{
    public GameObject CarControl;
    public GameObject Dreamcar01;

    void Start()
    {
        CarController.m_Topspeed = 200f;
        CarControl.GetComponent<CarController>().enabled = true;
        CarControl.GetComponent<CarUserControl>().enabled = true;
        Dreamcar01.GetComponent<CarController>().enabled = true;
        Dreamcar01.GetComponent<CarAIControl>().enabled = true;
    }
}


//using UnityEngine;
//using UnityStandardAssets.Vehicles.Car;

//public class CarControlActive : MonoBehaviour
//{
//    public GameObject CarControl;

//    void Start()
//    {
//        CarControl.GetComponent<CarController>().enabled = true;
//        CarControl.GetComponent<CarUserControl>().enabled = true;
//    }
//}