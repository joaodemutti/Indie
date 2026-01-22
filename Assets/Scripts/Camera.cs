using UnityEngine;

public class FreeCameraController : MonoBehaviour
{
    public Vector3 centerPoint = new Vector3(0,2f); // 🆕 Set in Inspector
    public float distanceToCenter = 20.0f;
    public float moveSpeed = 10.0f;
    public float rotationSpeed = 5.0f;
    public float zoomSpeed = 6.0f;
    public float minZoom = 5.0f;
    public float maxZoom = 60.0f;

    private float yaw = 0f;
    private float pitch = 20f;

    void Start()
    {
        // Initialize yaw/pitch based on current rotation
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;

        // Position the camera at the correct offset from the defined center point
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -distanceToCenter);
        transform.position = centerPoint + offset;
        transform.LookAt(centerPoint);
    }

    void Update()
    {
        HandleMovement();
        HandleRotation();
        HandleZoom();

        // Update camera position based on yaw/pitch/distance to center
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -distanceToCenter);
        transform.position = centerPoint + offset;
        transform.LookAt(centerPoint);
    }

    void HandleMovement()
    {
        Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));

        if (input.magnitude > 0.01f)
        {

            Vector3 direction = Quaternion.Euler(0, yaw, 0) * input.normalized;
            centerPoint += direction * moveSpeed * Time.deltaTime *(Input.GetKey(KeyCode.LeftShift)?2:1);
            
        }
    }

    void HandleRotation()
    {
        if (Input.GetMouseButton(2))
        {
            yaw += Input.GetAxis("Mouse X") * rotationSpeed;
            pitch -= Input.GetAxis("Mouse Y") * rotationSpeed;
            pitch = Mathf.Clamp(pitch, 2.5f, 85f);
        }
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distanceToCenter -= scroll * zoomSpeed;
        distanceToCenter = Mathf.Clamp(distanceToCenter, minZoom, maxZoom);
    }
}
