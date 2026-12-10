using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Boss : Enemy
{
    [Header("Attacks")]
    [SerializeField] private ShootAttack shootAttack;
    [SerializeField] private BossMeleeAttack meleeAttack;

    [Header("Hunting")]
    [Tooltip("Speed while the player has been out of sight for a while, so running around cover doesn't work")]
    [SerializeField] private float huntSpeed = 5f;
    [Tooltip("Seconds out of sight before the boss starts hunting; hiding to reload is fine")]
    [SerializeField] private float huntDelay = 2f;

    [Header("Second Phase")]
    [SerializeField, Range(0f, 1f)] private float phaseTwoHealthFraction = 0.5f;
    [SerializeField] private float phaseTwoSpeed = 8.5f;
    [SerializeField] private float transitionDuration = 1.5f;
    [SerializeField] private float blinkInterval = 0.15f;

    [Header("Visuals")]
    [SerializeField] private Renderer body;
    [SerializeField] private MeshFilter bodyMesh;
    [SerializeField] private Mesh phaseTwoMesh;
    [SerializeField] private Color phaseTwoColor = Color.red;
    [SerializeField] private Color windupColor = Color.yellow;

    [Header("Second Phase Sounds")]
    [SerializeField] private AudioClip roarSound;
    [SerializeField] private AudioSource alarm;

    [Header("Events")]
    [SerializeField] private UnityEvent onPhaseTwo;
    [SerializeField] private UnityEvent onDeath;

    private bool _isPhaseTwo;
    private bool _isTransitioning;
    private bool _hasSeenPlayer;
    private float _lastSeenTime;
    private Color _normalColor;

    protected override void Awake()
    {
        base.Awake();
        CurrentAttack = shootAttack;
        _normalColor = body.material.color;
    }

    protected override void Update()
    {
        if (_isTransitioning || meleeAttack.IsDashing)
        {
            StopMoving();
            return;
        }

        // Once it has seen the player, the boss always heads for where they are, not where it last saw them,
        // so it comes around cover from the other side instead of trailing behind.
        if (_hasSeenPlayer)
        {
            Alert();
        }

        base.Update();

        if (SeesPlayer)
        {
            _hasSeenPlayer = true;
            _lastSeenTime = Time.time;
        }

        if (!_isPhaseTwo)
        {
            SetSpeed(Time.time - _lastSeenTime > huntDelay ? huntSpeed : Speed);
        }
    }

    public override void TakeDamage(float damageAmount)
    {
        if (_isTransitioning)
        {
            return;
        }

        base.TakeDamage(damageAmount);

        if (!_isPhaseTwo && Health > 0f && Health <= MaxHealth * phaseTwoHealthFraction)
        {
            StartCoroutine(EnterPhaseTwo());
        }
    }

    public void ShowWindup(bool isWindingUp)
    {
        body.material.color = isWindingUp ? windupColor : _normalColor;
    }

    protected override void Die()
    {
        onDeath.Invoke();
        base.Die();
    }

    private IEnumerator EnterPhaseTwo()
    {
        _isPhaseTwo = true;
        _isTransitioning = true;
        Sound.Play(roarSound);
        alarm.Play();
        onPhaseTwo.Invoke();

        bool isHighlighted = true;

        for (float time = 0f; time < transitionDuration; time += blinkInterval)
        {
            body.material.color = isHighlighted ? phaseTwoColor : _normalColor;
            isHighlighted = !isHighlighted;

            yield return new WaitForSeconds(blinkInterval);
        }

        bodyMesh.sharedMesh = phaseTwoMesh;
        body.material.color = _normalColor;
        CurrentAttack = meleeAttack;
        SetSpeed(phaseTwoSpeed);
        _isTransitioning = false;
    }
}