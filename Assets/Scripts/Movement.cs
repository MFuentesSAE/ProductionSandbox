using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed;
    public Vector3 inputVector, movementVector;
    public Camera playerCam;
    public Rigidbody rb;

    void Start()
    {
        playerCam = Camera.main;
    }


    void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        inputVector = new Vector3(Input.GetAxis("Horizontal"),0, Input.GetAxis("Vertical"));

        float cameraForward = playerCam.transform.eulerAngles.y;

        Vector3 relativeToCameraDirection = (Quaternion.Euler(0, cameraForward, 0) * inputVector).normalized;
        movementVector = relativeToCameraDirection * speed;
        //movementVector.y = velocity.y;
        rb.linearVelocity = new Vector3(movementVector.x, rb.linearVelocity.y, movementVector.z);
    }
}
