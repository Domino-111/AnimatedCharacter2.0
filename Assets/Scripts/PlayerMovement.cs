using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float currentSpeed = 3, walkSpeed = 3, sprintSpeed = 6;
    public float speedLerp = 4.0f; // How quick will the character accelerate/decelerate
    public Transform modelMesh;
    public float jumpForce = 4;
    public bool grounded = true;

    private Rigidbody rb;
    private Vector3 movementVector; // Direction of movement
    private Vector3 meshDirection; // Direction the mesh faces

    public bool equipped = false;
    public GameObject sword;

    private Animator ani;
    private float xMotion, zMotion;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        ani = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        meshDirection = transform.forward;
    }

    void Update()
    {
        // Ground Check - BoxCast for more accuracy
        grounded = Physics.BoxCast(transform.position + Vector3.up, Vector3.one * 0.5f, Vector3.down, modelMesh.rotation, 0.7f);

        // Forward direction - modified vector using the camera's direction with no y-axis
        Vector3 flatForward = new Vector3(Camera.main.transform.forward.x, 0, Camera.main.transform.forward.z).normalized;
        Vector3 flatSide = new Vector3(Camera.main.transform.right.x, 0, Camera.main.transform.right.z).normalized;

        // Calculate the movementVector using WASD
        movementVector = (flatForward * Input.GetAxis("Vertical")) + (flatSide * Input.GetAxis("Horizontal"));
        movementVector = Vector3.ClampMagnitude(movementVector, 1);

        // Determine the mesh's rotation - Face forward if I'm using the right mouse button else face the movementVector (e.g. right if moving right)
        if (Input.GetMouseButton(1))
        {
            meshDirection = Vector3.Slerp(meshDirection, flatForward, 5 * Time.deltaTime);
        }

        else
        {
            meshDirection = Vector3.Slerp(meshDirection, movementVector.magnitude > 0 ? movementVector : meshDirection, 5 * Time.deltaTime);
        }

        modelMesh.rotation = Quaternion.LookRotation(meshDirection);

        // Jumping - Apply jumpForce to y if I'm touching the ground
        if (grounded && Input.GetKeyDown(KeyCode.Space))
        {
            //rb.AddForce(0, jumpForce, 0, ForceMode.Impulse);
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        }

        // Sprinting - Move currentSpeed between walk and run if we're moving, set to 0 if we're not
        if (movementVector.magnitude > 0)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed, speedLerp * Time.deltaTime);
        }

        else
        {
            currentSpeed = 0;
        }

        // Animation Triggers
        ani.SetBool("isWalking?", movementVector.magnitude > 0);
        ani.SetBool("isRunning?", Input.GetKey(KeyCode.LeftShift));
        ani.SetBool("Locked?", Input.GetMouseButton(1));

        zMotion = Mathf.MoveTowards(zMotion, Input.GetAxis("Vertical"), 5 * Time.deltaTime);
        xMotion = Mathf.MoveTowards(xMotion, Input.GetAxis("Horizontal"), 5 * Time.deltaTime);
        ani.SetFloat("Z", zMotion);
        ani.SetFloat("X", xMotion);

        if (equipped == true && Input.GetMouseButtonDown(0))
        {
            ani.SetTrigger("Swing");
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            equipped = !equipped;
            ani.SetBool("Equipped", equipped);
        }

        ani.SetBool("Grounded?", grounded);
    }

    // Every 0.02 seconds (50 fps)
    void FixedUpdate()
    {
        rb.linearVelocity = (movementVector * currentSpeed) + (Vector3.up * rb.linearVelocity.y);
    }
}
