using UnityEngine;


public class CarController : MonoBehaviour
{
    public float currentSpeed = 0f;
    public float acceleration = 5f;
    public float speed=200f;
    public float turnSpeed = 110f;
    public float maxSpeed=120;
    public FloatingJoystick joystick;
        void Update()
        {
        float turn = joystick.Horizontal;

        // Keyboard steering
        if (Input.GetKey(KeyCode.A))
            turn = -1f;
        else if (Input.GetKey(KeyCode.D))
            turn = 1f;

        if (MobileInput.accelerate || Input.GetKey(KeyCode.W))
        {
            currentSpeed += acceleration * Time.deltaTime;
        }
        else if (MobileInput.brake || Input.GetKey(KeyCode.S))
        {
            currentSpeed -= acceleration * Time.deltaTime;
        }

        currentSpeed = Mathf.Clamp(currentSpeed, 0, maxSpeed);

            transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);
             transform.Rotate(Vector3.up * turn * turnSpeed * Time.deltaTime);
        }
    }
    

