using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private float speedModifier = 20f;
    private float turnSpeedModifier = 45f;
    private float horizontalInput;
    private float verticalInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        // Move the vehicle forward or backwards based on user input.
        transform.Translate(Vector3.forward * Time.deltaTime * speedModifier * verticalInput);
        // Turns the vehicle left or right based on user input.
        transform.Rotate(Vector3.up, turnSpeedModifier * horizontalInput * Time.deltaTime);
    }
}
