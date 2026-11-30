using UnityEngine;
using UnityEngine.Splines;
using System.Collections;
using UnityEngine.UIElements;
using UnityEngine.U2D;
using Unity.Mathematics;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using Unity.VisualScripting;

public class Golem : Wander_Enemy
{
    [Header("Stats")]
    [SerializeField] private float _aimTime = 1.0f;
    [SerializeField] private float _reloadTime = 2.0f;

    [SerializeField] private float _aimRadius = 4.0f;
    [SerializeField] private float _slamColliderRadius = 1.0f;
    [SerializeField] private float _slamTriggerRadius = 2.0f;
    [SerializeField] private float _slamCooldown = 2.0f;

    [Header("Setup")]
    [SerializeField] private GameObject _rockPrefab;
    [SerializeField] private ParticleSystem _slamParticles;

    [SerializeField] private SplineContainer _rockSplinePath;

    [SerializeField] private int _initialRockAmount = 5;

    /// <summary>
    /// The orbit speed of the Golem's rocks around their rotation path.
    /// </summary>
    [SerializeField] private float _orbitSpeed = 0.1f;
    private float _splineLength = 0.0f;
    private const int SplineSampleCount = 512;
    private float[] _splineParameters;
    private float[] _splineDistances;

    private List<GameObject> _rocks;
    private List<Rigidbody2D> _rockRigidBodies;
    private List<SplineObject> _rockSplineObjects;
    private CircleCollider2D _slamCollider;
    private Animator _animator;
    private Vector2 _rockTarget = new Vector2(1,1);
    private Vector2 _defaultRockTarget = new Vector2(1, 1);

    /// <summary>
    /// Simple state check to see if the initial set of rocks have been spawned
    /// </summary>
    private bool _initialRocksSpawned = false;

    /// <summary>
    /// Tracks whether the rock GOs are enabled. Prevents repeated SetActive() calls when
    /// the golem switches states
    /// </summary>
    private bool _rocksActive = false;

    public enum State{ Sleeping = 0, Waking = 1, Attacking = 2, Aiming = 3, Shooting = 4, Slamming = 5, Dead = 6 }
    public State CurrentState { get; private set; } = State.Sleeping;
    public bool Moving { get { return (CurrentState == State.Attacking); } }
    public bool Damaged { get { return _health < _initialHealth / 2; } }
    public float MoveAngle { get { return Globals.GetAngleInDegFromVec(_target - (Vector2)_rb.transform.position); } }
    [SerializeField] private int _state = 0;

    // Animation fields 
    private int _animStateID = Animator.StringToHash("State");
    private int _animMoveDirID = Animator.StringToHash("MoveDirection");
    private int _animDamageedID = Animator.StringToHash("Damaged");
    private int _animMovingID = Animator.StringToHash("Moving");

    public State MoveState
    {
        get
        {
            /*
            if (CurrentState == State.Charging)
                return State.Charging;
            if (CurrentState == State.Rolling)
                return State.Rolling;

            if (CurrentState == State.Attacking)
                return State.Attacking;
            */
            return State.Sleeping; 
        }
    }

    protected override void Awake()
    {
        base.Awake();

        _animator = GetComponent<Animator>();
        _rockTarget = _defaultRockTarget;

        _initialHealth = 4;
        _health = _initialHealth;

        // Set up fields for the golem's projectiles
        _rocks = new List<GameObject>(_initialRockAmount);
        _rockRigidBodies = new List<Rigidbody2D>(_initialRockAmount);
        _rockSplineObjects = new List<SplineObject>(_initialRockAmount);
        CacheSplineArcLength();

        // Set up fields for slam attacks
        _slamCollider = this.AddComponent<CircleCollider2D>();
        _slamCollider.radius = _slamColliderRadius;
        _slamCollider.isTrigger = true;
        _slamCollider.enabled = false;
        // Adding damage object fields so that the slam damages other objects/enemies
        DamageObject slamColliderDamageObj = _slamCollider.AddComponent<DamageObject>();
        slamColliderDamageObj.Damage = 2;
    }
    

    protected override void Start()
    {
        base.Start();

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && spriteRenderer.sprite != null)
        {
            // Forces the material to explicitly bind the texture to the URP stencil block
            spriteRenderer.material.SetTexture("_MainTex", spriteRenderer.sprite.texture);
        }
    }

    protected void Update()
    {
        if (CurrentState == State.Sleeping && Detection())
        {
            StartCoroutine("WakeUp", 0.5f);
            CurrentState = State.Waking;
        }

        _state = (int)CurrentState;
        _animator.SetInteger("State", _state);
        _animator.SetBool(_animDamageedID, Damaged);

        _animator.SetBool(_animMovingID, Moving);
        _animator.SetFloat(_animMoveDirID, (int)Globals.DirFromAngle(MoveAngle));
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        //The attack method handles logic for if the golem should throw a projectile or slam
        if (CurrentState == State.Attacking)
        {
            Attack();

            _target = _player.transform.position;

            //If the golem is currently aiming at the player (_rockTarget == _defaultRockTarget), they shouldn't be moving
            if (_rockTarget == _defaultRockTarget && _rocks.Count > 0)
            {
                _detectionCollider.radius = _aggroRadius;
            }
            else
            {
                Vector2 moveVector = Vector2.Normalize(_target - (Vector2)_rb.transform.position);
                _rb.AddForce(moveVector * MoveSpeedMult);
            }
        }

        // The parent sprite flipping, also flips the rocks completely 
        if(transform.localScale.x < 0)
        {
            // (this stops the flipping)
            transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
        }

        if (CurrentState != State.Sleeping)
        {
            UpdateRockPositions();
        }
    }

    /// <summary>
    /// Caches initial spline path values for rocks to move along later.
    /// Essentially creates points along the spline for the objects to move between
    /// based on the SplineSampleCount
    /// </summary>
    private void CacheSplineArcLength()
    {
        if (_rockSplinePath == null)
        {
            Debug.LogError("Rock spline path is not assigned.", this);
            return;
        }

        _splineParameters = new float[SplineSampleCount + 1];
        _splineDistances = new float[SplineSampleCount + 1];

        _rockSplinePath.Evaluate(0f, out float3 previousPosition, out _, out _);
        for (int i = 1; i <= SplineSampleCount; i++)
        {
            float t = i / (float)SplineSampleCount;
            _rockSplinePath.Evaluate(t, out float3 position, out _, out _);
            Vector3 previous = new Vector3(previousPosition.x, previousPosition.y, previousPosition.z);
            Vector3 current = new Vector3(position.x, position.y, position.z);
            _splineDistances[i] = _splineDistances[i - 1] + Vector3.Distance(previous, current);
            _splineParameters[i] = t;
            previousPosition = position;
        }

        _splineLength = _splineDistances[SplineSampleCount];
    }
    
    /// <summary>
    /// A timer for playing the wakup animation
    /// </summary>
    /// <param name="awakeTime">How long before the enemy should start attacking. 
    /// Should ideally be the length of the golem-awake animation</param>
    private IEnumerator WakeUp(float awakeTime)
    {
        _animator.Play("golem-awake");
        yield return new WaitForSeconds(awakeTime);
        CurrentState = State.Attacking;
    }


    /// <summary>
    /// Calculates the next position for each rock rigidBody to be moved along the spline
    /// </summary>
    private void UpdateRockPositions()
    {
        if (!_rockSplinePath || _splineLength <= 0f) return;

        for (int i = 0; i < _rockRigidBodies.Count; i++)
        {
            Rigidbody2D rb = _rockRigidBodies[i];
            SplineObject splineObj = _rockSplineObjects[i];
            if (rb == null || splineObj == null) continue;

            splineObj.DistanceAlongSpline += _orbitSpeed * Time.fixedDeltaTime;
            splineObj.DistanceAlongSpline = Mathf.Repeat(splineObj.DistanceAlongSpline, _splineLength);

            rb.MovePosition(EvaluateSplinePosition(splineObj.DistanceAlongSpline));
        }
    }

    /// <summary>
    /// Calculates where the rigidbody should be along the spline based
    /// on its relative position between the sample points. 
    /// </summary>
    /// <param name="distance">The distance the rigidbody is along the spline</param>
    /// <returns>Vector3 representing the adjusted positional value of the object along the spline</returns>
    private Vector2 EvaluateSplinePosition(float distance)
    {
        float targetDistance = Mathf.Repeat(distance, _splineLength);
        int low = 0;
        int high = _splineDistances.Length - 1;
        while (low < high)
        {
            int middle = (low + high) / 2;
            if (_splineDistances[middle] < targetDistance)
                low = middle + 1;
            else
                high = middle;
        }

        int upperIndex = Mathf.Clamp(low, 1, _splineDistances.Length - 1);
        float lowerDistance = _splineDistances[upperIndex - 1];
        float upperDistance = _splineDistances[upperIndex];
        float segmentLength = upperDistance - lowerDistance;
        float fraction = segmentLength > 0f
            ? (targetDistance - lowerDistance) / segmentLength
            : 0f;
        float t = Mathf.Lerp(_splineParameters[upperIndex - 1], _splineParameters[upperIndex], fraction);

        _rockSplinePath.Evaluate(t, out float3 position, out _, out _);
        return new Vector3(position.x, position.y, position.z);
    }

    protected override void Attack()
    {
        //Debug.Log("attacking - " + _rocks.Count);
        // Golem default behavior (has rocks)
        if(_rocks.Count > 0)
        {
            // If the player gets too close, the golem stomps
            if (Vector2.Distance(_player.transform.position, _rb.transform.position) < _slamTriggerRadius)
            {
                StartCoroutine("Slam");
            }

            // If the player gets close enough, the golem stops, aims for a sec, then fires a rock towards the players POS
            else if (Vector2.Distance(_player.transform.position, _rb.transform.position) < _aimRadius)
            {
                _rb.linearVelocity = new Vector2(0, 0);
                StartCoroutine("AimAndLaunchRock");
            }
        }
        else
        {
            // If the golem is out of rocks, just check to see if it's close enough to slam
            // Desired behavior is for the golem to chase the player until they can hit them
            // If the player gets too close, the golem stomps
            if (Vector2.Distance(_player.transform.position, _rb.transform.position) < _slamTriggerRadius)
            {
                StartCoroutine("Slam");
            }
        }
    }

    protected override void PlayerOutOfRange()
    {
        // Reset detection range to sleeping range
        _detectionCollider.radius = detectionRadius;
        _animator.Play("golem-sleep");
        CurrentState = State.Sleeping;
        
        // Reset rocks
        foreach(GameObject rock in _rocks)
        {
            rock.SetActive(false);
        }
        _rocksActive = false;
    }

    protected override bool Detection()
    {
        // If the player's position overlaps with a point on the detection circle's collider or the enemy gets hit, attack
        if (_detectionCircle.GetComponent<CircleCollider2D>().OverlapPoint(_player.transform.position) || _initialHealth != _health)  
        {
            if (_rockSplinePath == null || _splineLength <= 0f || _rockPrefab == null)
                return false;

            // Once the player is detected, create the rocks
            if(!_initialRocksSpawned)
            {
                CreateRocks();
                _initialRocksSpawned = true;
            }

            if (!_rocksActive)
            {
                foreach (GameObject rock in _rocks)
                {
                    rock.SetActive(true);
                }
                _rocksActive = true;
            }
            return true;
        }
        return false;
    }

    /// <summary>
    /// Creates the initial rocks for the golem
    /// </summary>
    private void CreateRocks()
    {
        for (int i = 0; i < _initialRockAmount; i++)
        {
            float distance = (i / (float)_initialRockAmount) * _splineLength;
            Vector2 position = EvaluateSplinePosition(distance);
            GameObject rock = Instantiate(_rockPrefab, position, Quaternion.identity);
            Rigidbody2D rb = rock.GetComponent<Rigidbody2D>();
            SplineObject splineObject = rock.GetComponent<SplineObject>();
            if (!rb || !splineObject)
            {
                // If either the rigidbody or spline object is null
                Debug.LogError("Each rock prefab must have a Rigidbody2D and SplineObject component.", rock);
                continue;
            }

            _rocks.Add(rock);
            _rockRigidBodies.Add(rb);
            _rockSplineObjects.Add(splineObject);
            splineObject.DistanceAlongSpline = distance;
            rb.position = position;
        }

        _rocksActive = true;
    }

    protected override void TakeDamage(Collider2D collision)
    { 
        if (!collision.gameObject.GetComponent<DamageObject>() || CurrentState == State.Sleeping)
        {
            // Not a damage object or we're sleeping, don't do anything
            return;
        }

        // If the golem has rocks still, destroy one of the rocks
        if (_rocks.Count > 0)
        {
            DestructibleObject destroyedRock = _rocks[_rocks.Count - 1].GetComponent<DestructibleObject>();
            if(destroyedRock)
            {
                ClearRockAtIndex(_rocks.Count - 1);
                destroyedRock.DestroyObject();
            }
        }
        else
        {
            // If the golem has no rocks, it takes damage
            _health -= collision.gameObject.GetComponent<DamageObject>().Damage;
        }

        if (_health <= 0)
        {
            CurrentState = State.Dead;

            StartCoroutine("DeathAnimation");
        }
    }

    private IEnumerator DeathAnimation()
    {
        _animator.Play("golem-dead");

        yield return new WaitForSeconds(1f);

        gameObject.SetActive(false);
    }

    protected override void Wander()
    {
        // Stops the golem from wandering
        _rb.linearVelocity = new Vector2(0,0);
    }

    #region RockLaunchingMethods
    
    /// <summary>
    /// Waits for aimTime, and then launches a rock. State adjustments for shooting are done here
    /// </summary>
    /// <returns></returns>
    IEnumerator AimAndLaunchRock()
    {
        CurrentState = State.Aiming;
        yield return new WaitForSeconds(_aimTime);
        CurrentState = State.Shooting;

        LaunchRock();

        yield return new WaitForSeconds(_reloadTime);
        CurrentState = State.Attacking;
        _rockTarget = _defaultRockTarget;
        //_attackCooldownTimer = 0;
    }

    /// <summary>
    /// Retrieves the projectile components of the rock
    /// to be launched, and launchese it towards the player.
    /// </summary>
    private void LaunchRock()
    {
        // No rocks left to launch
        if(_rocks.Count <= 0)
        {
            return;
        }

        GameObject rockToLaunch = _rocks[_rocks.Count-1];
        _rockTarget = _player.transform.position - rockToLaunch.transform.position;
        Projectile rockProj = rockToLaunch.GetComponent<Projectile>();
        EarthBarrierObject rockEbo = rockToLaunch.GetComponent<EarthBarrierObject>();

        // Remove game object from rock list
        ClearRockAtIndex(_rocks.Count - 1);

        // Enable scripts on the rock projectile
        rockProj.enabled = true;
        rockEbo.enabled = true;

        // Launch rock projectile
        rockProj.LaunchProjectile(_rockTarget);
    }

    /// <summary>
    /// Cleans up rock values at a given index from each
    /// internal list storing rock information
    /// </summary>
    /// <param name="index"></param>
    private void ClearRockAtIndex(int index)
    {
        _rocks.RemoveAt(index);
        _rockRigidBodies.RemoveAt(index);
        _rockSplineObjects.RemoveAt(index);
    }
    #endregion

    /// <summary>
    /// Performs a slam attack
    /// </summary>
    /// <returns></returns>
    private IEnumerator Slam()
    {
        CurrentState = State.Slamming;

        _animator.Play("golem-slam"); //Animation
        yield return new WaitForSeconds(0.2f); //Delay slam slightly after animation starts to give player reaction time

        // Prevent slams while this coroutine is running
        //_canSlam = false;

        // TODO: We will want to have functionality to play the slam
        // animation. When the startup is done and the golem slams,
        // enable the collider and play the particle effects and all that stuff.
        // For now, we are just going to spawn the particle effects and enable the collider
        _rb.linearVelocity = Vector2.zero;
        _slamCollider.enabled = true;
        ParticleSystem p = Instantiate(_slamParticles, transform.position, transform.rotation);
        // Make sure the size of the particles scales dynamically to the collider size
        p.transform.localScale *= _slamColliderRadius;

        // Wait until particle effect is finished
        while (p&& p.IsAlive())
        {
            yield return null;
        }

        _slamCollider.enabled = false;
        // Wait for cooldown to be done, and then reset state values
        yield return new WaitForSeconds(_slamCooldown);
        CurrentState = State.Attacking;
        _rockTarget = new Vector2(1, 1);
    }
}
