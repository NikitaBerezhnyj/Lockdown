using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Boss : Enemy
{
    [Header("Attacks")]
    [SerializeField] private ShootAttack shootAttack;
    [SerializeField] private BossMeleeAttack meleeAttack;

    [Header("Second Phase")]
    [SerializeField, Range(0f, 1f)] private float phaseTwoHealthFraction = 0.5f;
    [SerializeField] private float phaseTwoSpeed = 8.5f;
    [SerializeField] private float transitionDuration = 1.5f;
    [SerializeField] private float blinkInterval = 0.15f;

    [Header("Colors")]
    [SerializeField] private Renderer body;
    [SerializeField] private Color phaseTwoColor = Color.red;
    [SerializeField] private Color windupColor = Color.yellow;

    [Header("Events")]
    [SerializeField] private UnityEvent onPhaseTwo;
    [SerializeField] private UnityEvent onDeath;

    private bool _isPhaseTwo;
    private bool _isTransitioning;

    protected override void Awake()
    {
        base.Awake();
        CurrentAttack = shootAttack;
    }

    protected override void Update()
    {
        if (_isTransitioning || meleeAttack.IsSwinging)
        {
            StopMoving();
            return;
        }

        base.Update();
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
        body.material.color = isWindingUp ? windupColor : phaseTwoColor;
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
        onPhaseTwo.Invoke();

        Color normalColor = body.material.color;
        bool isHighlighted = true;

        for (float time = 0f; time < transitionDuration; time += blinkInterval)
        {
            body.material.color = isHighlighted ? phaseTwoColor : normalColor;
            isHighlighted = !isHighlighted;

            yield return new WaitForSeconds(blinkInterval);
        }

        body.material.color = phaseTwoColor;
        CurrentAttack = meleeAttack;
        SetSpeed(phaseTwoSpeed);
        _isTransitioning = false;
    }
}