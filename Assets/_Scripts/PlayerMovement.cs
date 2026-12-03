using System;
using System.Collections;
using Unity.Properties;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.VFX;

public class PlayerMovement : MonoBehaviour
{
    [Header("======| Actions Reference |======")]
    [SerializeField] private InputActionReference _moveActionReference;
    [SerializeField] private InputActionReference _runActionReference;
    [SerializeField] private InputActionReference _dashActionReference;
    [SerializeField] private InputActionReference _lightAttackActionReference;
    [SerializeField] private InputActionReference _heavyAttackActionReference;
    [SerializeField] private InputActionReference _spell1;

    [Header("======| Player Movement |======")]
    [SerializeField] private int _walkSpeed = 5;
    [SerializeField] private int _runSpeed = 15;
    [SerializeField] private float _rotationSpeed = 360f;

    [Header("======| Components Reference |======")]
    [SerializeField] private PlayerState _playerState;
    [SerializeField] private Animator _animator;

    [Header("======| VFX |======")]
    [SerializeField] private VisualEffect _vfxRunCircle;
    [SerializeField] private VisualEffect _vfxRunFollow;
    [SerializeField] private GameObject _skill1;
    [SerializeField] private GameObject _dissolve;
    [SerializeField] private GameObject _dissolve1;
    private Material dissolveMaterial1;
    private Material dissolveMaterial2;

    private int _layerIndex;
    private bool _isMovementInputActive;
    private bool _isRunInputHeld;
    private PlayerState.PlayerStateEnum _lastState;

    void Start()
    {
        _playerState = GetComponent<PlayerState>();
        _layerIndex = _animator.GetLayerIndex("Top Layer");

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        SetupInputActions();

        if (_vfxRunFollow != null)
        {
            _vfxRunFollow.Stop();
        }

        dissolveMaterial1 = _dissolve.GetComponent<MeshRenderer>().material;
        dissolveMaterial2 = _dissolve1.GetComponent<MeshRenderer>().material;
        dissolveMaterial1.SetFloat("_Dissolve_Amount", -1f);
        dissolveMaterial2.SetFloat("_Dissolve_Amount", -1f);
    }

    private void SetupInputActions()
    {
        _moveActionReference.action.Enable();
        _runActionReference.action.Enable();
        _dashActionReference.action.Enable();
        _lightAttackActionReference.action.Enable();
        _heavyAttackActionReference.action.Enable();
        _spell1.action.Enable();

        _moveActionReference.action.started += Move_started;
        _moveActionReference.action.canceled += Move_canceled;

        _runActionReference.action.started += Run_started;
        _runActionReference.action.canceled += Run_canceled;

        _dashActionReference.action.started += Dash_started;
        _lightAttackActionReference.action.started += LightAttack_started;
        _heavyAttackActionReference.action.started += HeavyAttack_started;
        _spell1.action.started += SpellOne_started;
    }

    private void Update()
    {
        UpdateMovementState();
        ExecuteStateAction();
    }

    private void UpdateMovementState()
    {
        // Ne change l'état que si on n'est pas dans un état bloquant
        if (_playerState.IsInLockingState())
            return;

        if (_isMovementInputActive)
        {
            if (_isRunInputHeld)
                _playerState.SetState(PlayerState.PlayerStateEnum.RUN);

            else
                _playerState.SetState(PlayerState.PlayerStateEnum.WALK);
        }
        else
        {
            _playerState.SetState(PlayerState.PlayerStateEnum.IDLE);
        }
    }

    private void ExecuteStateAction()
    {
        PlayerState.PlayerStateEnum currentState = _playerState.GetPlayerState();

        // Détecte le changement d'état pour les triggers
        bool stateChanged = currentState != _lastState;
        _lastState = currentState;

        if (stateChanged && currentState != PlayerState.PlayerStateEnum.RUN)
        {
            _vfxRunFollow.Stop();
        }
        //if (stateChanged && currentState != PlayerState.PlayerStateEnum.SKILL1)
        //{
        //    _skill1.SetActive(false);
        //}

        switch (currentState)
        {
            case PlayerState.PlayerStateEnum.IDLE:
                SetAnimatorIdle();
                break;

            case PlayerState.PlayerStateEnum.WALK:
                SetAnimatorWalk();
                Move(_walkSpeed);
                break;

            case PlayerState.PlayerStateEnum.RUN:
                if (stateChanged)
                {
                    _vfxRunCircle.Play();
                    _vfxRunFollow.Play();
                }
                SetAnimatorRun();
                Move(_runSpeed);
                break;

            case PlayerState.PlayerStateEnum.DASH:
                if (stateChanged)
                {
                    SetAnimatorAction();
                    _animator.SetTrigger("dash");
                }
                break;

            case PlayerState.PlayerStateEnum.LIGHTATTACK:
                if (stateChanged)
                {
                    SetAnimatorAction();
                    _animator.SetTrigger("lightAttack");
                }
                break;

            case PlayerState.PlayerStateEnum.HEAVYATTACK:
                if (stateChanged)
                {
                    SetAnimatorAction();
                    _animator.SetTrigger("heavyAttack");
                }
                break;

            case PlayerState.PlayerStateEnum.SKILL1:
                if (stateChanged)
                {
                    SetAnimatorAction();
                    _animator.SetTrigger("breakdance");
                    //_skill1.SetActive(true);
                }
                break;

            case PlayerState.PlayerStateEnum.SKILL2:
                if (stateChanged)
                {
                    SetAnimatorAction();
                }
                break;
        }
    }

    public void Dissolve()
    {
        StartCoroutine(DissolveCoroutine());
    }

    IEnumerator DissolveCoroutine()
    {
        float startValue = -1f;
        float endValue = 1f;
        float elapsed = 0f;
        float duration = 2f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float dissolveValue = Mathf.Lerp(startValue, endValue, t);

            dissolveMaterial1.SetFloat("_Dissolve_Amount", dissolveValue);
            dissolveMaterial2.SetFloat("_Dissolve_Amount", dissolveValue);

            yield return null;
        }

        dissolveMaterial1.SetFloat("_Dissolve_Amount", endValue);
        dissolveMaterial2.SetFloat("_Dissolve_Amount", endValue);
    }


    private void SetAnimatorIdle()
    {
        _animator.SetLayerWeight(_layerIndex, 1);
        _animator.SetBool("isWalking", false);
        _animator.SetBool("isRunning", false);
    }

    private void SetAnimatorWalk()
    {
        _animator.SetLayerWeight(_layerIndex, 1);
        _animator.SetBool("isWalking", true);
        _animator.SetBool("isRunning", false);
    }

    private void SetAnimatorRun()
    {
        _animator.SetLayerWeight(_layerIndex, 1);
        _animator.SetBool("isWalking", false);
        _animator.SetBool("isRunning", true);
    }

    private void SetAnimatorAction()
    {
        _animator.SetLayerWeight(_layerIndex, 0);
    }

    private void Move(int speed)
    {
        Vector2 moveInput = _moveActionReference.action.ReadValue<Vector2>();

        if (moveInput == Vector2.zero)
            return;

        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDirection = camForward * moveInput.y + camRight * moveInput.x;

        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            _rotationSpeed * Time.deltaTime
        );

        transform.position += moveDirection * (speed * Time.deltaTime);
    }

    #region Input Events

    private void Move_started(InputAction.CallbackContext obj)
    {
        _isMovementInputActive = true;
    }

    private void Move_canceled(InputAction.CallbackContext obj)
    {
        _isMovementInputActive = false;
    }

    private void Run_started(InputAction.CallbackContext obj)
    {
        _isRunInputHeld = true;
    }

    private void Run_canceled(InputAction.CallbackContext obj)
    {
        _isRunInputHeld = false;
    }

    private void Dash_started(InputAction.CallbackContext obj)
    {
        _playerState.SetState(PlayerState.PlayerStateEnum.DASH);
    }

    private void LightAttack_started(InputAction.CallbackContext obj)
    {
        _playerState.SetState(PlayerState.PlayerStateEnum.LIGHTATTACK);
    }

    private void HeavyAttack_started(InputAction.CallbackContext obj)
    {
        _playerState.SetState(PlayerState.PlayerStateEnum.HEAVYATTACK);
    }

    private void SpellOne_started(InputAction.CallbackContext context)
    {
        _playerState.SetState(PlayerState.PlayerStateEnum.SKILL1);
    }

    #endregion

    private void OnDestroy()
    {
        _moveActionReference.action.Disable();
        _runActionReference.action.Disable();
        _dashActionReference.action.Disable();
        _lightAttackActionReference.action.Disable();
        _heavyAttackActionReference.action.Disable();
        _spell1.action.Disable();
    }
}