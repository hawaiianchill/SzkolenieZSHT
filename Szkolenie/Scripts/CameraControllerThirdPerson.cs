using UnityEngine;

public class CameraControllerThirdPerson : MonoBehaviour
{
    public Transform target;
    public float distance = 6f;
    public float height = 3f;
    public float mouseSensitivity = 120f;
    public float returnSpeed = 1.5f;
    public float minPitch = -30f;
    public float maxPitch = 60f;
    public float maxYawOffset = 60f;

    private float yaw;
    private float pitch = 20f;
    private bool isMoving;

    void Start()
    {
        yaw = target.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (!target) return;

        isMoving = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S);

        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        yaw += mouseX * mouseSensitivity * Time.deltaTime;
        pitch -= mouseY * mouseSensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        if (isMoving)
        {
            float baseYaw = target.eulerAngles.y;
            yaw = Mathf.Clamp(yaw, baseYaw - maxYawOffset, baseYaw + maxYawOffset);

            if (Mathf.Abs(mouseX) < 0.01f)
                yaw = Mathf.Lerp(yaw, baseYaw, Time.deltaTime * returnSpeed);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 direction = rotation * Vector3.back;

        transform.position = target.position + Vector3.up * height + direction * distance;
        transform.LookAt(target.position + Vector3.up * height);
    }
}