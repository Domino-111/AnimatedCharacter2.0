using UnityEngine;

public class CameraPivot : MonoBehaviour
{
    public float sensitivity;

    public float minClamp = -30, maxClamp = 30;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        transform.Rotate(0, Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime, 0, Space.World);

        transform.Rotate(-Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime, 0, 0, Space.Self);

        float xRot = transform.eulerAngles.x;
        if (xRot > 180)
        {
            xRot -= 360;
        }
        xRot = Mathf.Clamp(xRot, minClamp, maxClamp);
        transform.eulerAngles = new Vector3(xRot, transform.eulerAngles.y, 0);
    }
}
