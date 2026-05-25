using UnityEngine;
using UnityEngine.InputSystem; // novo Input System

public class CameraController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float lookSpeed = 2f;

    private float yaw = 0f;
    private float pitch = 0f;
    private Vector2 moveInput;
    private Vector2 lookInput;

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse != null)
        {
            lookInput = mouse.delta.ReadValue();
        }

        yaw += lookInput.x * lookSpeed * Time.deltaTime;
        pitch -= lookInput.y * lookSpeed * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -90f, 90f);

        transform.eulerAngles = new Vector3(pitch, yaw, 0f);

        var keyboard = Keyboard.current;
        Vector3 move = Vector3.zero;
        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed) move += transform.forward;
            if (keyboard.sKey.isPressed) move -= transform.forward;
            if (keyboard.aKey.isPressed) move -= transform.right;
            if (keyboard.dKey.isPressed) move += transform.right;
        }

        transform.position += move * moveSpeed * Time.deltaTime;
    }
}