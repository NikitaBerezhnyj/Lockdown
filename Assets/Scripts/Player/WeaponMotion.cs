using UnityEngine;

// Weapon movement done in code, without animation clips: bob while walking, recoil, a dip on reload,
// a lowered pose while sprinting and a raise when a weapon is taken out.
public class WeaponMotion
{
    private const float BobFrequency = 9f;
    private const float SprintBobMultiplier = 1.4f;
    private const float AimBobMultiplier = 0.15f;
    private static readonly Vector2 BobSize = new Vector2(0.015f, 0.012f);

    private const float RecoilPerStrength = 2.5f;
    private const float RecoilDistance = 0.12f;
    private const float RecoilAngle = 12f;
    private const float RecoilReturnSpeed = 10f;

    private static readonly Vector3 SprintOffset = new Vector3(0.04f, -0.08f, 0f);
    private static readonly Vector3 SprintAngles = new Vector3(10f, -25f, 5f);
    private const float SprintBlendSpeed = 8f;
    private const float SprintBlockAfterShot = 0.4f;

    private const float DipDepth = 0.18f;
    private const float DipAngle = 25f;

    private const float RaiseTime = 0.25f;
    private const float RaiseDepth = 0.35f;
    private const float RaiseAngle = 30f;

    private readonly PlayerMovement _movement;

    private float _bobTime;
    private float _bobWeight;
    private float _recoil;
    private float _sprintWeight;
    private float _sprintAllowedTime;
    private float _dipStartTime = float.NegativeInfinity;
    private float _dipDuration = 1f;
    private float _raiseStartTime = float.NegativeInfinity;

    public Vector3 Position { get; private set; }
    public Quaternion Rotation { get; private set; } = Quaternion.identity;

    public WeaponMotion(PlayerMovement movement)
    {
        _movement = movement;
    }

    // strength: the weapon's recoil, 0..1.
    public void Kick(float strength)
    {
        _recoil = Mathf.Clamp01(_recoil + strength * RecoilPerStrength);
        _sprintWeight = 0f;
        _sprintAllowedTime = Time.time + SprintBlockAfterShot;
    }

    public void Dip(float duration)
    {
        _dipStartTime = Time.time;
        _dipDuration = duration;
    }

    public void Raise()
    {
        _raiseStartTime = Time.time;
    }

    public void Update(float deltaTime, bool isAiming)
    {
        // Bob: a small figure eight in step with walking; almost none while aiming or in the air.
        float move = _movement.IsGrounded ? _movement.MoveAmount : 0f;
        float targetBob = move * (isAiming ? AimBobMultiplier : 1f);
        _bobWeight = Mathf.Lerp(_bobWeight, targetBob, 10f * deltaTime);
        _bobTime += deltaTime * BobFrequency * (_movement.IsSprinting ? SprintBobMultiplier : 1f);
        Vector3 bob = new Vector3(Mathf.Sin(_bobTime) * BobSize.x, Mathf.Sin(_bobTime * 2f) * BobSize.y, 0f) * _bobWeight;

        _recoil = Mathf.Lerp(_recoil, 0f, RecoilReturnSpeed * deltaTime);

        bool isSprintPose = _movement.IsSprinting && !isAiming && Time.time >= _sprintAllowedTime;
        _sprintWeight = Mathf.MoveTowards(_sprintWeight, isSprintPose ? 1f : 0f, SprintBlendSpeed * deltaTime);
        float sprint = Mathf.SmoothStep(0f, 1f, _sprintWeight);

        float dip = Pulse((Time.time - _dipStartTime) / _dipDuration);
        float raise = 1f - EaseOut((Time.time - _raiseStartTime) / RaiseTime);

        Position = bob
            + Vector3.back * (_recoil * RecoilDistance)
            + SprintOffset * sprint
            + Vector3.down * (dip * DipDepth + raise * RaiseDepth);

        Rotation = Quaternion.Euler(
            -_recoil * RecoilAngle + SprintAngles.x * sprint + dip * DipAngle + raise * RaiseAngle,
            SprintAngles.y * sprint,
            SprintAngles.z * sprint + dip * DipAngle * 0.5f);
    }

    // 0 -> 1 -> 0 over t = 0..1, and 0 outside it.
    private static float Pulse(float t)
    {
        return t > 0f && t < 1f ? Mathf.Sin(t * Mathf.PI) : 0f;
    }

    private static float EaseOut(float t)
    {
        t = Mathf.Clamp01(t);
        return 1f - (1f - t) * (1f - t);
    }
}
