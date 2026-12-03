using System.Collections;
using UnityEngine;

public class Golemite : Wander_Enemy
{
    [SerializeField] private float _chargeTime;
    [SerializeField] private float _rollTime;

    [SerializeField] private bool _hiding;

    private Animator _animator;

    public enum State{ Wandering = 0, Attacking = 1, Charging = 2, Rolling = 3, Dead = 4 }
    public State CurrentState { get; private set; } = State.Wandering;

    protected override void Awake()
    {
        base.Awake();

        _aggroRadius = 3 *  detectionRadius;
        _animator = GetComponent<Animator>();

        _wanderTime = (float)Random.Range(25, 50) / 50; // Wanders for 1-2 seconds
        _pauseTime = (float)Random.Range(1, 2) / 50; // Pauses for 0.5-1 seconds
        _target = new Vector2(1,1);

        _initialHealth = 2;
        _health = _initialHealth;

        _leftBound = _rb.transform.position.x - 3;
        _rightBound = _rb.transform.position.x + 3;
        _topBound = _rb.transform.position.y + 3;
        _bottomBound = _rb.transform.position.y - 3;
    }

    protected void Update()
    {
        _animator.SetInteger("State", (int)CurrentState);

        if(CurrentState != 0)
        {
            //Debug.Log((int)CurrentState);
        }
            

        if (Detection() && CurrentState == State.Wandering)
        {
            //Debug.Log("Player Detected");
            CurrentState = State.Attacking;
            _rb.linearVelocity = new Vector2(0, 0);
        }

        //_attackCooldownTimer += Time.deltaTime;

        //if (_attackCooldownTimer > _attackCooldown)
        //{
        //    _attacking = false;
        //}
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        // Once the player is detected, the enemy allways goes towards their location to attack
        if (CurrentState == State.Attacking && _target == new Vector2(1,1))
        {
            Attack();
            _rb.transform.position = Vector2.MoveTowards(
                _rb.transform.position,
                _player.transform.position,
                1.5f * MoveSpeedMult * Time.deltaTime);
            _detectionCollider.radius = _aggroRadius;
        }

        if (CurrentState == State.Rolling)
        {
            _rb.transform.position = Vector2.MoveTowards(
                _rb.transform.position,
                _target,
                5 * MoveSpeedMult * Time.deltaTime);
        }
        
    }

    protected override void Attack()
    {
        // If the player gets close enough, the rock stops, rolls for a sec, then dashes towards the players POS
        if (Vector2.Distance(_player.transform.position, _rb.transform.position) < 2)
        {
            _rb.linearVelocity = new Vector2(1, 1) * MoveSpeedMult;
            _target = _player.transform.position;
            StartCoroutine("RollTimer");
        }
    }
    
    protected override void PlayerOutOfRange()
    {
        CurrentState = State.Wandering;
        _detectionCollider.radius = detectionRadius;
    }

    protected override void Wander()
    {
        if (!_hiding)
        {
            _wanderTime = (float)Random.Range(25, 50) / 50;
            _pauseTime = (float)Random.Range(10, 25) / 50;

            base.Wander();
        }
    }

    protected override void TakeDamage(Collider2D collision)
    {

        base.TakeDamage(collision);

        if (_health <= 0)
        {
            StopAllCoroutines();
            _rb.simulated = false;

            CurrentState = State.Dead;

            StartCoroutine("DeathAnimation");
        }
    }

    private IEnumerator DeathAnimation()
    {
        yield return new WaitForSeconds(0.8f);

        Destroy(gameObject);
    }

    IEnumerator RollTimer()
    {

        CurrentState = State.Charging;
        yield return new WaitForSeconds(_chargeTime);
        _target = _player.transform.position + (_player.transform.position - _rb.transform.position)*2;
        CurrentState = State.Rolling;
        yield return new WaitForSeconds(_rollTime);
        CurrentState = State.Attacking;
        _target = new Vector2(1, 1);
        //_attackCooldownTimer = 0;
    }

}
