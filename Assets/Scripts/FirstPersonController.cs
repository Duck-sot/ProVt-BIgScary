using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    private CharacterController characterController;
    [SerializeField] private float walkSpeed;
    [SerializeField] private float mouseSensativity;
    [SerializeField] private float minMouseYValue;
    [SerializeField] private float maxMouseYValue;
    private float verticalRotation;
    private Camera mainCamera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        mainCamera = Camera.main;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        HandleRotation();
        HandleMovement();
    }

    void HandleMovement()
    {
        float verticalSpeed = Input.GetAxis("Vertical") * walkSpeed;
        float horizontalSpeed = Input.GetAxis("Horizontal") * walkSpeed;
        Vector3 movementVector = new(horizontalSpeed, 0, verticalSpeed);
        movementVector = transform.rotation * movementVector;
        if(Input.GetKey(KeyCode.LeftShift)) movementVector *= 2f;
        characterController.SimpleMove(movementVector);
    }

    void HandleRotation()
    {
        float mouseXRotation = Input.GetAxis("Mouse X");
        float mouseYRotation = Input.GetAxis("Mouse Y");

        transform.Rotate(0, mouseXRotation * mouseSensativity, 0);

        verticalRotation -= mouseYRotation * mouseSensativity;
        verticalRotation = Mathf.Clamp(verticalRotation, minMouseYValue, maxMouseYValue);
        mainCamera.transform.localRotation = Quaternion.Euler(verticalRotation, 0, 0);
    }
}
