using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeedMultiplier = 1f;
    
    public GameObject charObj;
    public GameObject charObj2;
    public CinemachineCamera followCameraPrefab;

    private const float Speed = 1f;
    private float _speedMultiplier;
    private const float RotationSpeed = 720f;
    private bool bCanMove;
    private Vector2 _input;
    private Vector3 _moveDirection;
    private Rigidbody _rigidbody;
    private Animator _animator;
    private Camera _mainCamera;
    private CinemachineCamera _followCamera;

    private void Awake()
    {
        switch (SelectData.SelectNumber)
        {
            case 0: // debug
                charObj.SetActive(true);
                charObj2.SetActive(false);
                break;
            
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
        _rigidbody.angularDamping = 20f;
        _rigidbody.mass = 1f;
        _rigidbody.linearDamping = 1f;
        
        _animator = GetComponentInChildren<Animator>();
        
        _mainCamera = Camera.main;

        _followCamera = Instantiate(followCameraPrefab, transform);
        _followCamera.Follow = charObj.activeInHierarchy ? charObj.transform : charObj2.transform;
        _followCamera.transform.rotation = Quaternion.Euler(23f, 0f, 0f);
        
        var cineMachineFollow = _followCamera.GetComponent<CinemachineFollow>();
        cineMachineFollow.FollowOffset = new Vector3(0f, 2.15f, -3.0f);

        _speedMultiplier = moveSpeedMultiplier;
        bCanMove = true;
    }

    private void FixedUpdate()
    {
        if(!bCanMove) return;
        
        ProcessTranslate();
        ProcessRotate();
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

        _moveDirection = Vector3.ClampMagnitude(new Vector3(_input.x, 0f, _input.y), 1f);

        var isMove = _moveDirection.magnitude >= 0.001f;
        _animator.SetBool(AnimationHashToParam.IsMove, isMove);
        _rigidbody.linearVelocity = new Vector3(
            _moveDirection.x * (Speed * _speedMultiplier), 
            currentVelocity.y,
            _moveDirection.z * (Speed * _speedMultiplier));
    }
    
    private void ProcessRotate()
    {
        if (_moveDirection.sqrMagnitude < 0.001f)
            return;

        var targetRotation = Quaternion.LookRotation(
            _moveDirection,
            Vector3.up
        );

        var rotation = Quaternion.RotateTowards(
            _rigidbody.rotation,
            targetRotation,
            RotationSpeed * Time.fixedDeltaTime
        );

        _rigidbody.MoveRotation(rotation);
    }

    public void SetShouldStop(bool value) => bCanMove = value;
}
