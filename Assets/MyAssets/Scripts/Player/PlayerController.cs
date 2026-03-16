using System;
using System.Collections;
using Unity.PlasticSCM.Editor.WebApi;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Initialisation")]
    [SerializeField] float playerMass = 80f;
    public enum CameraMode {FirstPerson, ThirdPerson};
    [SerializeField] CameraMode cameraMode = CameraMode.FirstPerson;
    Camera mainCam => Camera.main;

    [Header("Move settings")]
    [SerializeField] float walkspeed = 2f;
    [SerializeField] float runMult = 4f;
    [SerializeField] float jumpMult = 4f;
    public float currentSpeed{ get; private set;}
    [SerializeField] int maxJumpCount = 1;
    [Header("Ground and Slope detection")]
    [SerializeField] float maxSlopeAngle = 45f;
    [SerializeField] LayerMask groundmask;

    bool isJump = false;
    bool isMoving = false;
    bool isGround = true;
    Vector3 moveDirection;
    int jumpCount;
    [Header("Stairs detection")]
    [SerializeField] float stepHeight = 0.5f;

    Rigidbody rb => GetComponent<Rigidbody>();

    void Start()
    {
        Initialize();
        isJump = false;
    }

    void LateUpdate()
    {
        UpdateRotation(moveDirection);
    }

    void UpdateRotation(Vector3 rotateDirection)
    {
        switch (cameraMode)
        {
            case CameraMode.FirstPerson:
                Vector3 camForward = mainCam.transform.forward;
                camForward.y = 0;
                transform.forward = camForward.normalized;
                break;
            case CameraMode.ThirdPerson:
                if(isMoving)transform.forward = rotateDirection.normalized;
                break;
        }
    }

    void FixedUpdate()
    {
        Movement();
        Jump();
    }

    void Movement()
    {
        Vector3 velocity = rb.linearVelocity;
        RaycastHit hit;
        isGround = GroundCheck(out hit);

        float slopeAngle = Vector3.Angle(hit.normal, Vector3.up);

        if (isGround)
        {
            if (slopeAngle <= maxSlopeAngle)
            {
                Vector3 moveDir = CalculateMoveDirection();
                moveDir = Vector3.ProjectOnPlane(moveDir, hit.normal);
                velocity.x = moveDir.x;
                velocity.z = moveDir.z;
            }
            else
            {
                Vector3 slopeDirection = Vector3.ProjectOnPlane(Vector3.down, hit.normal);
                velocity += slopeDirection * currentSpeed;
            } 
        }
        rb.linearVelocity = velocity;
    }

    void Jump()
    {
        if (isJump && jumpCount < maxJumpCount)
        {
            rb.AddForce(Vector3.up * jumpMult ,ForceMode.VelocityChange);
            jumpCount++;
        }
    }

    void Initialize()
    {
        isSprinting = false;
        rb.mass = playerMass;
        currentSpeed = walkspeed;
        isJump = false;
    }

    Vector3 CalculateMoveDirection()
    {
        currentSpeed = isSprinting ? walkspeed * runMult : walkspeed;
        currentSpeed = isMoving ? currentSpeed : 0f;
        Vector3 cameraReltiveMove = TransformToCameraSpace(moveDirection);

        Vector3 newDirection = cameraReltiveMove * currentSpeed;
        newDirection.y = rb.linearVelocity.y;

        return newDirection;
    }

    public void SetMoveMode(CameraMode setMode)
    {
        cameraMode = setMode;
    }

    bool GroundCheck(out RaycastHit hit)
    {
        CapsuleCollider playerCollider = GetComponent<CapsuleCollider>();
        float radius = playerCollider.radius;
        float distance = playerCollider.height * 0.5f;

        if (Physics.SphereCast(transform.position, radius, Vector3.down, out hit, distance, groundmask))
        {
            jumpCount = 0;
            return true;
        }
        return false;
    }

    /*void DetectStairs()
    {
        CapsuleCollider capsuleCollider = GetComponent<CapsuleCollider>();
        float radius = capsuleCollider.radius * 0.9f;
        float halfHeight = (capsuleCollider.height  * 0.5f) - radius;

        Vector3 bottom = transform.position - Vector3.up * halfHeight;
        Vector3 top = transform.position + Vector3.up * halfHeight;

        if (Physics.CapsuleCast(point1,point2, radius ,transform.forward, out hit, 2f, groundmask))
        {
                float height = hit2.point.y - point2.y;

                if (height > 0 && height <= stepHeight)
                {
                    rb.AddForce
                }
            }
        }
    }*/

    #region inputs

    public void OnMove(InputValue context)
    {
        Vector2 moveInput = context.Get<Vector2>();
        moveDirection = new Vector3(moveInput.x,0,moveInput.y);
        isMoving = moveInput.x !=0 || moveInput.y !=0;
    }

    Vector3 TransformToCameraSpace(Vector3 input)
    {
        float splitX, splitZ;
        splitX = input.x;
        splitZ = input.z;
        Vector3 camX,camZ;
        camX = mainCam.transform.right * splitX;
        camZ = mainCam.transform.forward * splitZ;
        Vector3 finaldirection = camX + camZ;
        finaldirection.y = 0;
        return finaldirection;  
    }

    public void OnJump(InputValue context)
    {
        isJump = context.Get<float>() > 0 ? true : false;
    }

    bool isSprinting = false;
    public void OnSprint(InputValue context)
    {
        isSprinting = !isSprinting;
    }

    #endregion
}
