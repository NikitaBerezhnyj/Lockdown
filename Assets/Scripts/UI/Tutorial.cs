using System.Linq;
using UnityEngine;

// The first level's tutorial: all controls on a card in the start room, then a reminder of the kick at the crates.
public class Tutorial : MonoBehaviour
{
    private const string KeyColor = "#9D9580";
    private const string KickColor = "#D4574C";

    [Tooltip("The controls card is shown until the player walks past this point (along Z)")]
    [SerializeField] private Transform startRoomExit;
    [SerializeField] private float crateDistance = 3.5f;

    private TutorialHint _hint;
    private Transform _player;
    private Breakable[] _crates;
    private bool _hasLeftStartRoom;
    private bool _hasKickedCrate;

    private void Start()
    {
        _hint = FindAnyObjectByType<TutorialHint>();
        _player = FindAnyObjectByType<InputManager>().transform;
        _crates = FindObjectsByType<Breakable>(FindObjectsSortMode.None)
            .Where(breakable => breakable.DropsLoot)
            .ToArray();

        _player.GetComponent<PlayerKick>().Struck += OnKickStruck;
    }

    // Shooting a crate open does not count: the reminder stays until the player has tried the kick.
    private void OnKickStruck(IDamageable target)
    {
        _hasKickedCrate |= target is Breakable breakable && breakable.DropsLoot;
    }

    private void Update()
    {
        UpdateControlsCard();
        UpdateKickReminder();
    }

    private void UpdateControlsCard()
    {
        _hasLeftStartRoom |= _player.position.z > startRoomExit.position.z;

        if (_hasLeftStartRoom)
        {
            _hint.HideControls();
        }
        else
        {
            _hint.ShowControls(Localization.Get("CONTROLS"), GetControlsText());
        }
    }

    private void UpdateKickReminder()
    {
        if (!_hasKickedCrate && _crates.Any(crate => crate != null && IsNear(crate)))
        {
            string key = Colored(ControlSettings.GetHint("Kick"), KickColor);
            _hint.ShowReminder(string.Format(Localization.Get("{0} to strike"), key));
        }
        else
        {
            _hint.HideReminder();
        }
    }

    // Height is ignored: pivots of the player and the crates differ.
    private bool IsNear(Breakable crate)
    {
        Vector3 offset = crate.transform.position - _player.position;
        offset.y = 0f;

        return offset.sqrMagnitude <= crateDistance * crateDistance;
    }

    // Built from the player's own keys or buttons, as set in the settings.
    private static string GetControlsText()
    {
        // A keyboard has a key per weapon, a gamepad cycles through them.
        string weapons = LastUsedDevice.IsGamepad
            ? ControlSettings.GetHint("NextWeapon")
            : $"[{ControlSettings.GetBindingText("Weapon1", false)}-{ControlSettings.GetBindingText("Weapon4", false)}]";

        return string.Join("\n",
            Row("Movement", "Move"),
            Row("Look", "Look"),
            Row("Sprint", "Sprint"),
            Row("Jump", "Jump"),
            Row("Interact", "Interact"),
            Row("Fire", "Fire"),
            Row("AlternateFire", "Aim"),
            Row("Reload", "Reload"),
            Colored(FormatRow(ControlSettings.GetHint("Kick"), "Kick"), KickColor),
            FormatRow(Colored(weapons, KeyColor), "Weapons"));
    }

    private static string Row(string actionName, string label) =>
        FormatRow(Colored(ControlSettings.GetHint(actionName), KeyColor), label);

    // Keys in one column, what they do in the other.
    private static string FormatRow(string key, string label) => $"{key}<pos=46%>{Localization.Get(label)}";

    private static string Colored(string text, string color) => $"<color={color}>{text}</color>";
}
