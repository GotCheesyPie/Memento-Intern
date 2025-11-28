using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FPController : MonoBehaviour
{
    public float speed = 5.0f;
    public float runSpeed = 10.0f;
    public float jumpSpeed = 8.0f;
    public float gravity = 20.0f;
    public Camera playerCamera;
    public float lookSpeed = 2.0f;
    public float XRotationLimit = 45.0f;

    private CharacterController controller;
    Vector3 moveDirection = Vector3.zero;
    float rotationX = 0;

    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float curSpeedX = Input.GetAxis("Horizontal") * speed;
        float curSpeedY = Input.GetAxis("Vertical") * speed;
        moveDirection = forward * curSpeedY + right * curSpeedX;
        
        if(!controller.isGrounded){
            moveDirection.y -= gravity * Time.deltaTime;
        }

        if(Input.GetButton("Jump") && controller.isGrounded){
            moveDirection.y = jumpSpeed;
        }
    
        controller.Move(moveDirection * Time.deltaTime);

        rotationX -= Input.GetAxis("Mouse Y") * lookSpeed;
        rotationX = Mathf.Clamp(rotationX, -XRotationLimit, XRotationLimit);
        playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
    }
}
