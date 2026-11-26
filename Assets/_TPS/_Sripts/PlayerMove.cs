using UnityEngine;
using Unity.Cinemachine;
using Unity.VisualScripting;
using System.ComponentModel.Design.Serialization;
using UnityEngine.Animations.Rigging;

public class PlayerMove : MonoBehaviour
{
    PlayerShoot PS;
    TPS_InputActions tpsInputs;
    CharacterController cc;
    Animator _anim;

    [Header("Cameras")]
    public CinemachineCamera moveCamera;
    public CinemachineCamera aimCamera;
    public CinemachineCamera scopeCamera;
    [SerializeField] CinemachineThirdPersonFollow shoulderFollow;
    [SerializeField] private float shoulderTarget = 1;
    public float shoulderSwitchSpeed = 10;

    [Header("MovementControlls")]
    public float moveSpeed = 3;
    [SerializeField] private Vector2 moveInput;
    [SerializeField] private Vector2 aimInput;

    [Header("Rotation and Aiming")]
    public Transform cameraFollow;
    public Transform standPosition;
    public Transform crouchPosition;
    public float crouchSpeed = 8;
    [SerializeField] private float xRotate, yRotate;
    public float mouseSensitivity = 0.25f;
    public float yMin, yMax;
    public Rig playerRig;

    [Header("Player Physics")]
    public Vector3 playerVelocity;
    public float gravityForce = -10;
    public float groundForce = -2;
    public Transform groundCheck;
    public LayerMask groundLayer;

    [Header("Booleans")]
    public bool isZoomed;
    public bool isAiming;
    public bool isScoped;
    [SerializeField] private bool isGrounded;
    [SerializeField] private bool isRunning;
    [SerializeField] private bool isCroutching;
    public bool rigSetUpMode;

        private void Awake()
    {
        tpsInputs = new TPS_InputActions();
        cc = GetComponent<CharacterController>();
        _anim = GetComponent<Animator>();
        PS = GetComponent<PlayerShoot>();

        //Set camera priorities
        moveCamera.Priority = 1;
        aimCamera.Priority = 0;
        scopeCamera.Priority = 0;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable() => tpsInputs.Enable();
    private void OnDisable() => tpsInputs.Disable();

    private void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, groundLayer);

        isRunning = tpsInputs.Player.Run.IsPressed();
        if (tpsInputs.Player.Croutch.triggered)
            isCroutching = !isCroutching;

        isAiming = tpsInputs.Player.Aim.IsPressed();
        if (isAiming && !isScoped) _anim.SetLayerWeight(1, 1);
        else _anim.SetLayerWeight(1, 0);

        HandleInput();
        HandleMovement();
        HandleAiming();
    }

    void HandleInput()
    {
        moveInput = tpsInputs.Player.Move.ReadValue<Vector2>();
        aimInput = tpsInputs.Player.Camera.ReadValue<Vector2>();


        
        xRotate += aimInput.x * mouseSensitivity;
        yRotate = Mathf.Clamp(yRotate - aimInput.y * mouseSensitivity, yMin, yMax);

        if (tpsInputs.Player.ShoulderSwitch.triggered && isAiming) 
            shoulderTarget = shoulderTarget > 0.5f ? 0 : 1;
    }

    void HandleMovement()
    {
        Vector3 moveDirection = (transform.forward * moveInput.y
            + transform.right * moveInput.x) * moveSpeed;
        
        //Set Gravity For Player
        if (!isGrounded) playerVelocity.y += gravityForce * Time.deltaTime;
        else if (playerVelocity.y < 0) playerVelocity.y = groundForce * Time.deltaTime;

        moveDirection.y += playerVelocity.y;
        cc.Move(moveDirection * Time.deltaTime);

       
        // PLayer Animations
        _anim.SetBool("crouch", isCroutching);
        _anim.SetFloat("xDirection", moveInput.x, 0.1f, Time.deltaTime);
        _anim.SetFloat("zDirection", moveInput.y, 0.1f, Time.deltaTime);
    }

    void HandleAiming()
    {
        playerRig.weight = isAiming ? 1 : 0;
        _anim.SetLayerWeight(0,isAiming ? 1 : 0); 
        shoulderFollow.CameraSide = Mathf.MoveTowards(shoulderFollow.CameraSide, shoulderTarget, shoulderSwitchSpeed * Time.deltaTime);

        isScoped = isAiming && PS.weaponID == 1 ? true : false;

        moveCamera.Priority = isAiming ? 0 : 1;
        aimCamera.Priority = (isAiming && !isScoped) ? 1 : -1;
        scopeCamera.Priority = isAiming && isScoped ? 1 : 0;
    }

    private void LateUpdate()
    {
        Transform marker = isCroutching ? crouchPosition : standPosition;
        cameraFollow.localPosition = Vector3.Lerp(cameraFollow.localPosition, marker.localPosition, crouchSpeed * Time.deltaTime);
        cameraFollow.localRotation = Quaternion.Euler(yRotate, 0, 0);
        //cameraFollow.localEulerAngles = new Vector3(yRotate,
        //    cameraFollow.localEulerAngles.y, cameraFollow.localEulerAngles.y);
        transform.rotation = Quaternion.Euler(0, xRotate, 0);
    }
}
