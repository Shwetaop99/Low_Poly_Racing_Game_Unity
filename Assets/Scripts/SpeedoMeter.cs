using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Speedometer : MonoBehaviour
{
    public CarController carController;
    public TextMeshProUGUI speedText;
    public float displaydSpeed = 0f;
    public float dispalyedSpeed;

    void Update()
    {
        displaydSpeed = Mathf.Lerp(dispalyedSpeed,
            carController.currentSpeed * 10,
            Time.deltaTime * 1f);
        speedText.text =
            Mathf.Round(displaydSpeed*10) + "km/h";
    }
}
    