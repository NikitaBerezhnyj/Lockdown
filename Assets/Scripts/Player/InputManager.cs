using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private InputSystem _inputSystem;
    private PlayerMovement _movement;
    private PlayerLook _look;
    private PlayerWeaponController _weaponController;
    private PlayerKick _kick;

    private bool _gamepadSprintToggled;

    public Vector2 Move => _inputSystem.Player.Movement.ReadValue<Vector2>();
    public Vector2 Look => _inputSystem.Player.Look.ReadValue<Vector2>();
    public bool Interact => _inputSystem.Player.Interact.WasPressedThisFrame();

    private void Awake()
    {
        _inputSystem = new InputSystem();
        _movement = GetComponent<PlayerMovement>();
        _look = GetComponent<PlayerLook>();
        _weaponController = GetComponent<PlayerWeaponController>();
        _kick = GetComponent<PlayerKick>();

        _inputSystem.Player.Jump.performed += ctx => _movement.Jump();
        _inputSystem.Player.NextWeapon.performed += ctx => _weaponController.SwitchWeapon(1);
        _inputSystem.Player.PreviousWeapon.performed += ctx => _weaponController.SwitchWeapon(-1);
        _inputSystem.Player.Weapon1.performed += ctx => _weaponController.SelectSlot(1);
        _inputSystem.Player.Weapon2.performed += ctx => _weaponController.SelectSlot(2);
        _inputSystem.Player.Weapon3.performed += ctx => _weaponController.SelectSlot(3);
        _inputSystem.Player.Weapon4.performed += ctx => _weaponController.SelectSlot(4);

        _inputSystem.Player.Sprint.performed += OnSprintPerformed;
    }

    private void OnEnable()
    {
        ControlSettings.Load(_inputSystem.asset);
        _inputSystem.Player.Enable();

        // Gameplay always runs with a hidden, locked cursor; menus unlock it themselves.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        _inputSystem.Player.Disable();
    }

    private void OnDestroy()
    {
        _inputSystem?.Dispose();
    }

    private void Update()
    {
        _weaponController.ProcessFire(_inputSystem.Player.Fire.IsPressed(), _inputSystem.Player.AlternateFire.IsPressed());

        if (_inputSystem.Player.Reload.WasPressedThisFrame())
        {
            _weaponController.Reload();
        }

        if (_inputSystem.Player.Kick.WasPressedThisFrame())
        {
            _kick.TryKick();
        }
    }

    private void FixedUpdate()
    {
        Vector2 move = Move;

        if (move.sqrMagnitude < 0.01f)
        {
            _gamepadSprintToggled = false;
        }

        bool keyboardSprint =
            _inputSystem.Player.Sprint.IsPressed() &&
            _inputSystem.Player.Sprint.activeControl?.device is Keyboard;

        bool isSprinting = keyboardSprint || _gamepadSprintToggled;

        _movement.ProcessMove(move, isSprinting);
    }

    private void LateUpdate()
    {
        bool isPointer = _inputSystem.Player.Look.activeControl?.device is Pointer;
        _look.ProcessLook(Look, isPointer);
    }

    private void OnSprintPerformed(InputAction.CallbackContext context)
    {
        if (context.control.device is Gamepad)
        {
            _gamepadSprintToggled = !_gamepadSprintToggled;
        }
    }
}