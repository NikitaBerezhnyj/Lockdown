using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ControlsScreen : MonoBehaviour
{
    private class Entry
    {
        public InputAction Action;
        public int Index;
        public bool CanRebind;
        public ControlRow Row;
    }

    private static readonly (string action, string label)[] Actions =
    {
        ("Movement", "Move"),
        ("Look", "Look"),
        ("Jump", "Jump"),
        ("Sprint", "Sprint"),
        ("Fire", "Fire"),
        ("AlternateFire", "Alternate fire"),
        ("Reload", "Reload"),
        ("Interact", "Interact"),
        ("Kick", "Kick"),
        ("NextWeapon", "Next weapon"),
        ("PreviousWeapon", "Previous weapon"),
        ("Weapon1", "Revolver"),
        ("Weapon2", "Shotgun"),
        ("Weapon3", "SMG"),
        ("Weapon4", "Grenade")
    };

    private static readonly Color InactiveTabColor = new Color(0.55f, 0.55f, 0.55f, 1f);

    [SerializeField] private Button keyboardTab;
    [SerializeField] private Button gamepadTab;
    [SerializeField] private GridLayoutGroup grid;
    [SerializeField] private ControlRow rowPrefab;
    [SerializeField] private Button resetButton;
    [SerializeField] private Button backButton;

    private readonly List<Entry> _entries = new List<Entry>();
    private InputSystem _input;
    private InputActionRebindingExtensions.RebindingOperation _rebinding;
    private int _rebindEndedFrame = -1;
    private bool _isGamepad;

    public event Action Closed;

    public bool IsOpen => gameObject.activeSelf;

    private void OnEnable()
    {
        _input = new InputSystem();
        ControlSettings.Load(_input.asset);

        keyboardTab.onClick.AddListener(ShowKeyboard);
        gamepadTab.onClick.AddListener(ShowGamepad);
        resetButton.onClick.AddListener(ResetBindings);
        backButton.onClick.AddListener(Hide);

        SetTabsVisible(Gamepad.current != null);
        Build();
    }

    private void OnDisable()
    {
        keyboardTab.onClick.RemoveListener(ShowKeyboard);
        gamepadTab.onClick.RemoveListener(ShowGamepad);
        resetButton.onClick.RemoveListener(ResetBindings);
        backButton.onClick.RemoveListener(Hide);

        _rebinding?.Dispose();
        _rebinding = null;
        _input.Dispose();
    }

    // Tabs exist only while a gamepad is connected; LB and RB switch between them.
    private void Update()
    {
        bool hasGamepad = Gamepad.current != null;

        if (gamepadTab.gameObject.activeSelf != hasGamepad)
        {
            SetTabsVisible(hasGamepad);

            if (!hasGamepad && _isGamepad)
            {
                SelectDevice(false);
                SelectFirstRow();
            }
        }

        if (!hasGamepad || _rebinding != null)
        {
            return;
        }

        if (Gamepad.current.rightShoulder.wasPressedThisFrame && !_isGamepad)
        {
            SelectDevice(true);
            SelectFirstRow();
        }
        else if (Gamepad.current.leftShoulder.wasPressedThisFrame && _isGamepad)
        {
            SelectDevice(false);
            SelectFirstRow();
        }
    }

    private void SetTabsVisible(bool isVisible)
    {
        keyboardTab.gameObject.SetActive(isVisible);
        gamepadTab.gameObject.SetActive(isVisible);
    }

    public void Show()
    {
        gameObject.SetActive(true);
        SelectFirstRow();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        Closed?.Invoke();
    }

    // The key that ends a rebind (Esc, B) must not also close the screen.
    public void GoBack()
    {
        if (_rebinding == null && Time.frameCount != _rebindEndedFrame)
        {
            Hide();
        }
    }

    private void ShowKeyboard()
    {
        SelectDevice(false);
    }

    private void ShowGamepad()
    {
        SelectDevice(true);
    }

    private void SelectDevice(bool isGamepad)
    {
        _isGamepad = isGamepad;
        Build();
    }

    private void Build()
    {
        foreach (Transform child in grid.transform)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        _entries.Clear();
        keyboardTab.image.color = _isGamepad ? InactiveTabColor : Color.white;
        gamepadTab.image.color = _isGamepad ? Color.white : InactiveTabColor;

        foreach ((string actionName, string label) in Actions)
        {
            InputAction action = _input.asset.FindAction("Player/" + actionName);

            for (int index = 0; index < action.bindings.Count; index++)
            {
                InputBinding binding = action.bindings[index];

                if (binding.isComposite || !IsForCurrentDevice(binding.path))
                {
                    continue;
                }

                bool canRebind = !binding.path.EndsWith("Stick") && !binding.path.EndsWith("/delta");
                string name = binding.isPartOfComposite ? $"{label} {Capitalize(binding.name)}" : label;
                Entry entry = new Entry { Action = action, Index = index, CanRebind = canRebind };

                entry.Row = Instantiate(rowPrefab, grid.transform);
                entry.Row.Set(Localization.Get(name), ControlSettings.GetBindingText(entry.Action, entry.Index), canRebind);
                entry.Row.Button.onClick.AddListener(() => StartRebind(entry));
                _entries.Add(entry);
            }
        }

        grid.constraintCount = Mathf.CeilToInt(_entries.Count / 2f);
    }

    private bool IsForCurrentDevice(string path)
    {
        return ControlSettings.IsForDevice(path, _isGamepad);
    }

    private static string Capitalize(string text)
    {
        return char.ToUpper(text[0]) + text.Substring(1);
    }

    private void Refresh()
    {
        foreach (Entry entry in _entries)
        {
            entry.Row.SetBinding(ControlSettings.GetBindingText(entry.Action, entry.Index));
        }
    }

    private void SelectFirstRow()
    {
        Entry first = _entries.Find(entry => entry.CanRebind);
        EventSystem.current.SetSelectedGameObject(first.Row.Button.gameObject);
    }

    private void StartRebind(Entry entry)
    {
        if (_rebinding != null)
        {
            return;
        }

        string oldPath = entry.Action.bindings[entry.Index].effectivePath;
        entry.Row.SetBinding(Localization.Get(_isGamepad ? "Press a button..." : "Press a key..."));

        InputActionRebindingExtensions.RebindingOperation operation = entry.Action
            .PerformInteractiveRebinding(entry.Index)
            .WithExpectedControlType("Button")
            .OnComplete(_ => FinishRebind(entry, oldPath))
            .OnCancel(_ => FinishRebind(entry, oldPath));

        if (_isGamepad)
        {
            operation
                .WithControlsHavingToMatchPath("<Gamepad>")
                .WithControlsExcluding("<Gamepad>/leftStick/*")
                .WithControlsExcluding("<Gamepad>/rightStick/*")
                .WithCancelingThrough("<Gamepad>/start");
        }
        else
        {
            operation
                .WithControlsHavingToMatchPath("<Keyboard>")
                .WithControlsHavingToMatchPath("<Mouse>")
                .WithCancelingThrough("<Keyboard>/escape");
        }

        _rebinding = operation.Start();
    }

    private void FinishRebind(Entry entry, string oldPath)
    {
        _rebinding.Dispose();
        _rebinding = null;
        _rebindEndedFrame = Time.frameCount;

        // A key can only do one thing: the action that had it takes the old key instead.
        string newPath = entry.Action.bindings[entry.Index].effectivePath;

        foreach (Entry other in _entries)
        {
            if (other != entry && other.CanRebind && other.Action.bindings[other.Index].effectivePath == newPath)
            {
                other.Action.ApplyBindingOverride(other.Index, oldPath);
            }
        }

        ControlSettings.Save(_input.asset);
        Refresh();
    }

    private void ResetBindings()
    {
        foreach (Entry entry in _entries)
        {
            if (entry.CanRebind)
            {
                entry.Action.RemoveBindingOverride(entry.Index);
            }
        }

        ControlSettings.Save(_input.asset);
        Refresh();
    }
}
