using UnityEngine;

public class MobileInput : MonoBehaviour
{
    public static bool accelerate = false;
    public static bool brake = false;

    public void AccelerateDown()
    {
        accelerate = true;
    }

    public void AccelerateUp()
    {
        accelerate = false;
    }

    public void BrakeDown()
    {
        brake = true;
    }

    public void BrakeUp()
    {
        brake = false;
    }
}