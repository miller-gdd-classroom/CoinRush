using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;

public class PlayerController : MonoBehaviour
{
    /// <summary>
    /// The purpose of this class is to handle the player's input and movement
    /// </summary>

    [SerializeField] private float speed = 5.0f;
    [SerializeField] private Vector2 startPosition;
    
    private Vector2 _moveInput;
    private InputSystem_Actions _input;
    private PlayerInfo _info;
    private Rigidbody2D _rb;
    
    private InputControlScheme _controlScheme;

    void OnEnable()
    {
        _input.Enable();
        GameManager.OnRestart += ResetPlayerPosition;
    }

    void OnDisable()
    {
        _input.Disable();
        GameManager.OnRestart -= ResetPlayerPosition;
    }
    void Awake()
    {
        _input = new();

        _input.Player.Move.performed += OnMovePerformed;
        _input.Player.Move.canceled += OnMoveCanceled;
    }

    void Start()
    {
        CacheReferences();
        SetUpControls();
    }
    void FixedUpdate()
    {
        Move();
    }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        _moveInput = Vector2.zero;
    }

    private void Move()
    {
        _rb.linearVelocity = _moveInput * speed;
    }

    private void CacheReferences()
    {
        _rb = GetComponent<Rigidbody2D>();
        _info = GetComponent<PlayerInfo>();
    }

    private void SetUpControls()
    {
        var user = InputUser.PerformPairingWithDevice(Keyboard.current);
        user.AssociateActionsWithUser(_input);

        var schemeName = $"Player{_info.GetIndex() + 1}";
        user.ActivateControlScheme(schemeName);
    }

    private void ResetPlayerPosition()
    {
        transform.position = startPosition;
    }

    public void SwapActionMaps(string map)
    {
        _input.Disable();

        switch (map)
        {
            case "Player":
                _input.Player.Enable();
                break;
            case "UI":
                _input.UI.Enable();
                break;
        }
    }
}
