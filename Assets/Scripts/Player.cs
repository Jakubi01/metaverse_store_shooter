using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeedMultiplier = 1f;
    [SerializeField] private float mouseSensitivity = 2f;
    
    public GameObject charObj;
    public GameObject charObj2;
    public CinemachineCamera followCameraPrefab;

    private const float Speed = 1f;
    private float _speedMultiplier;
    private const float RotationSpeed = 270f;
    private bool bCanMove;
    private Vector2 _input;
    private Vector3 _moveDirection;
    private Rigidbody _rigidbody;
    private Animator _animator;
    private Camera _mainCamera;
    private CinemachineCamera _followCamera;
    private const float CameraPitch = 10f;
    private CinemachineFollow _cineMachineFollow;
    private Vector3 _defaultFollowOffset;

    // 우클릭 회전용 변수
    private bool _isRightMouseButtonPressed;
    private Vector2 _mouseDelta;
    private float _currentYaw; 
    private float _targetYaw;

    private void Awake()
    {
        switch (SelectData.SelectNumber)
        {
            case 0: // debug
            case 1:
                charObj.SetActive(true);
                charObj2.SetActive(false);
                break;
            case 2:
                charObj.SetActive(false);
                charObj2.SetActive(true);
                break;
        }
        
        _rigidbody = GetComponentInChildren<Rigidbody>();
        _rigidbody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        _rigidbody.angularDamping = 20f;
        _rigidbody.mass = 1f;
        _rigidbody.linearDamping = 1f;
        
        _animator = GetComponentInChildren<Animator>();
        _mainCamera = Camera.main;

        GameObject activeChar = charObj.activeInHierarchy ? charObj : charObj2;
        _followCamera = Instantiate(followCameraPrefab, null);
        _followCamera.Follow = activeChar.transform;
        _followCamera.LookAt = activeChar.transform;
        
        _speedMultiplier = moveSpeedMultiplier;
        bCanMove = true;
        
        _cineMachineFollow = _followCamera.GetComponent<CinemachineFollow>();
        _defaultFollowOffset = new Vector3(0f, 2.15f, -3.0f);
        if (_cineMachineFollow != null)
        {
            _cineMachineFollow.FollowOffset = _defaultFollowOffset;
        }

        _currentYaw = transform.eulerAngles.y;
        _targetYaw = _currentYaw;
    }

    private void Update()
    {
        if (_isRightMouseButtonPressed)
        {
            _targetYaw += _mouseDelta.x * mouseSensitivity;
        }
    }

    private void FixedUpdate()
    {
        if(!bCanMove) return;
        
        ProcessTranslate();
        ProcessRotate();
    }

    private void LateUpdate()
    {
        // 부드러운 카메라 회전 보간
        _currentYaw = Mathf.Lerp(_currentYaw, _targetYaw, Time.deltaTime * 10f);
        UpdateCameraRotation();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (!enabled || !bCanMove)
        {
            _input = Vector2.zero;
            return;
        }
            
        _input = context.ReadValue<Vector2>();
    }
    
    public void OnRightClick(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            _isRightMouseButtonPressed = true;
        }
        else if (context.canceled)
        {
            _isRightMouseButtonPressed = false;
            _mouseDelta = Vector2.zero;
        }
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        _mouseDelta = _isRightMouseButtonPressed ? context.ReadValue<Vector2>() : Vector2.zero;
    }
    
    private void ProcessTranslate()
    {
        var currentVelocity = _rigidbody.linearVelocity;

        if (!isActiveAndEnabled)
        {
            _moveDirection = Vector3.zero;
            _animator.SetBool(AnimationHashToParam.IsMove, false);
            _rigidbody.linearVelocity = new Vector3(0f, currentVelocity.y, 0f);
            return;
        }

        Vector3 cameraForward = _mainCamera.transform.forward;
        Vector3 cameraRight = _mainCamera.transform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;
        cameraForward.Normalize();
        cameraRight.Normalize();

        _moveDirection = (cameraForward * _input.y + cameraRight * _input.x);
        _moveDirection = Vector3.ClampMagnitude(_moveDirection, 1f);

        var isMove = _moveDirection.magnitude >= 0.001f;
        _animator.SetBool(AnimationHashToParam.IsMove, isMove);
        
        float currentSpeed = Speed * _speedMultiplier;
        _rigidbody.linearVelocity = new Vector3(
            _moveDirection.x * currentSpeed, 
            currentVelocity.y,
            _moveDirection.z * currentSpeed
        );
    }
    
    private void ProcessRotate()
    {
        if (!(_moveDirection.sqrMagnitude >= 0.001f)) return;
        
        var targetRotation = Quaternion.LookRotation(_moveDirection, Vector3.up);
        var rotation = Quaternion.RotateTowards(
            _rigidbody.rotation,
            targetRotation,
            RotationSpeed * Time.fixedDeltaTime
        );

        _rigidbody.MoveRotation(rotation);
    }

    private void UpdateCameraRotation()
    {
        var cameraRotation = Quaternion.Euler(CameraPitch, _currentYaw, 0f);
        if (_cineMachineFollow)
        {
            _cineMachineFollow.FollowOffset = cameraRotation * _defaultFollowOffset;
        }
        _followCamera.transform.rotation = cameraRotation;
    }

    public void SetShouldStop(bool value) => bCanMove = value;
}