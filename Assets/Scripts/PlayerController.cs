using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RigidbodyPlayerController : MonoBehaviour
{
    
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float runSpeed = 9f;
    public float acceleration = 40f;
    public float deceleration = 25f;
    public float airControl = 0.3f;
    public LayerMask terrainLayers;
    public Transform cameraTransform;
    public Vector3 origin_offset = new Vector3(0,-0.5f,0);
    public Animator animator;

    [Header("Settings")]
    public bool can_fly = false;
    public bool can_jump = true;
    public bool can_wall_slide= false;
    public bool can_wall_jump = false;

    [Header("Jump")]
    public float jumpHeight = 1.5f;
    public float gravity = -20f;
    public float jumpBufferTime = 0.15f;

    [Header("Wall Jump")]
    public float wallJumpForce = 8f;
    public float wallJumpUpForce = 7f;
    public float wallSlideSpeed = 3f;
    public float wallCheckDistance = 0.3f;
    public LayerMask wallLayer;

    [Header("Fly Mode")]
    public float flySpeed = 10f;
    public float flyAcceleration = 20f;

    [Header("DEBUG")]
    public Rigidbody rb;
    public Vector3 move_velocity;
    public bool is_grounded;
    public bool is_flying = false;

    Vector3 wallNormal;
    bool isTouchingWall;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        if (can_fly) {
            //https://www.youtube.com/watch?v=ymNFyxvIdaM
            if (Input.GetKeyDown(KeyCode.V)) {
                is_flying = !is_flying;
            }

            if (is_flying) {
                FlyUpdate(Time.deltaTime);
                return;
            }
        }

        if (animator!=null){
            animator.SetBool("walking",rb.linearVelocity.magnitude>0.2f);
        }

        Vector3 origin = transform.position + origin_offset;
        is_grounded = Physics.Raycast(origin, Vector3.down, transform.localScale.y * 0.5f + 0.1f, terrainLayers, QueryTriggerInteraction.Ignore);

        if (can_jump && Input.GetButton("Jump") && is_grounded) {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x,Mathf.Sqrt(jumpHeight * -2f * gravity),rb.linearVelocity.z);
        }

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 input = cameraTransform.right * h + cameraTransform.forward * v;
        input.y = 0f;
        input = Vector3.ClampMagnitude(input, 1f);

        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
        Vector3 target_vel = input * speed;

        float cc = is_grounded ? 1f : Mathf.Clamp(airControl,0,1);
        float accel = (target_vel.sqrMagnitude > 0.01f) ? acceleration : deceleration;
        move_velocity = Vector3.Lerp(move_velocity, target_vel, accel * cc * Time.deltaTime);

        Vector3 currentVel = rb.linearVelocity;
        currentVel.x = move_velocity.x;
        currentVel.z = move_velocity.z;
        rb.linearVelocity = currentVel;

        isTouchingWall = false;
        Vector3 moveDir = move_velocity.normalized;
        if (moveDir.sqrMagnitude > 0.01f && !is_grounded) {
            Vector3 rayDir = Vector3.Cross(Vector3.up, moveDir).normalized;

            //https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/physics/raycast
            //I hate the fact it uses "out hit"
            if (Physics.Raycast(origin, rayDir, out RaycastHit hit, wallCheckDistance, wallLayer)) {
                isTouchingWall = true;
                wallNormal = hit.normal;
            }
            if (!isTouchingWall) {
                rayDir = -rayDir;
                if (Physics.Raycast(origin, rayDir, out hit, wallCheckDistance, wallLayer)){
                    isTouchingWall = true;
                    wallNormal = hit.normal;
                }
            }
        }

        if (can_wall_slide && isTouchingWall && rb.linearVelocity.y < 0)
        {
            Vector3 vel = rb.linearVelocity;
            vel.y = Mathf.Max(vel.y, -wallSlideSpeed);
            rb.linearVelocity = vel;
        }

        // Wall jump
        if (can_wall_jump && Input.GetButtonDown("Jump") && isTouchingWall && !is_grounded)
        {
            Vector3 vel = rb.linearVelocity;
            vel.x = wallNormal.x * wallJumpForce;
            vel.z = wallNormal.z * wallJumpForce;
            vel.y = wallJumpUpForce;
            rb.linearVelocity = vel;
        }
    }

    void FlyUpdate(float deltaTime)
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        float up = 0f;
        if (Input.GetKey(KeyCode.Space)) up += 1f;
        if (Input.GetKey(KeyCode.LeftControl)) up -= 1f;

        Vector3 input = cameraTransform.right * h + cameraTransform.forward * v + Vector3.up * up;
        input = Vector3.ClampMagnitude(input, 1f);

        float speed = Input.GetKey(KeyCode.LeftShift) ? flySpeed * 2f : flySpeed;
        Vector3 targetVelocity = input * speed;

        move_velocity = Vector3.Lerp(move_velocity, targetVelocity, flyAcceleration * deltaTime);

        rb.linearVelocity = move_velocity;
    }

    void checkInteract(){
        if (!Input.GetButtonDown("Fire1")) return;
        if (false){
            //bla bla bla add stuff here later... //TODO
        }
    }
}
