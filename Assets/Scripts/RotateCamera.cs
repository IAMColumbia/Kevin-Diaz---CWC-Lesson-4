using UnityEngine;

public class RotateCamera : MonoBehaviour
{
    private InputSystem_Actions controls;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controls = new InputSystem_Actions();
    }

    // Update is called once per frame
    void Update()
    {
        controls.Player.Enable();
        Debug.Log(controls.Player.Move);
    }
}
