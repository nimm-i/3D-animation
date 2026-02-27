using UnityEngine;

public class SpaceshipAnimator : MonoBehaviour
{
    public SpaceshipMaker spaceship;
    public LaunchPlatform platform;
    public SkyManager skyManager;

    public float flightDuration = 5f; // total time of the launch animation
    public float liftOffDelay = 2f; // delay before the ship starts rising
    public Vector3 startPos;
    private Vector3 endPos;
    private Quaternion startRot;

    // hitbox
    public float hitboxRadius = 4f;
    private GameObject hitboxObj;
    private float lastIncomingSpawnTime = -999f;

    // asteroids
    public GameObject asteroidPrefab;
    public int passingCount = 1;
    private Vector3 backgroundSpawnOffset = new Vector3(10f, 10f, 50f);
    private Vector3 spawnOffsetRange = new Vector3(5f, 5f, 10f);
    public float spawnDelay = 6.1f;
    public float spawnDistance = 55f;
    public float spawnRate = 0.1f;
    private float spawnTimer;
    public float spawnInterval = 1f;
    public int maxIncoming = 2;

    // dodging and tilting
    public float tiltAngle = 25f;
    public float tiltSpeed = 2f;
    public float dodgeOffset = 3f; // how far to move during a dodge
    public float dodgeDuration = 5f; // how long a dodge lasts
    public float rollChance = 0.5f; // chance of roll instead of tilt
    public float rollSpeed = 1.5f;
    private float dodgeCooldown = 0.6f;
    private float lastDodgeTime = -999f;

    private float targetX;
    private float baseX;
    private float smoothXVelocity;
    private bool isDodging;
    private float dodgeTimer;
    private bool doingRoll;
    private Quaternion preRollRotation;
    private float rollProgress;
    private int rollDirection;

    // moon landing
    public GameObject moonPrefab;
    private GameObject moon;
    public float moonDistance = 200f;
    public float moonApproachDuration = 5f;
    public bool startMoonApproach;
    private float moonApproachTime;
    private Vector3 moonApproachStartPos;
    private Vector3 moonApproachTargetPos;
    private bool gearsDeployed = false;
    public bool hasLanded;

    // saturn
    public GameObject saturnPrefab;
    private GameObject saturnInstance;
    private Vector3 saturnPosition = new Vector3(-239f, 88f, 191f);
    private Vector3 saturnRotation = new Vector3(6.53f, 0.68f, 8.5f);
    public float saturnSpawnDelay = 10f;

    // animation
    public float elapsed;
    private AnimationCurve heightCurve;
    private AnimationCurve speedCurve;

    // ---- SETUP ----
    void Start()
    {
        if (spaceship == null) spaceship = GetComponent<SpaceshipMaker>();
        if (platform == null) platform = FindObjectOfType<LaunchPlatform>();
        if (skyManager == null) skyManager = FindObjectOfType<SkyManager>();

        // starting position
        MeshFilter mf = spaceship.GetComponent<MeshFilter>();
        Bounds bounds = mf.mesh.bounds;
        Vector3 thrusterLocalPos = new Vector3(0, 0, bounds.min.z);
        Vector3 thrusterWorldPos = Quaternion.Euler(-90f, 0, 0) * thrusterLocalPos;

        float platformTop = platform.groundHeight + platform.platformHeight;
        float clearance = 0.4f;

        startPos = new Vector3(0.09f, platformTop - thrusterWorldPos.y + clearance, -0.25f);
        endPos = startPos + new Vector3(0f, 10f, 100f);

        // spawn the moon infront of the flight path
        if (moonPrefab != null)
        {
            Vector3 flightDirection = (endPos - startPos).normalized;
            Vector3 moonPos = endPos + flightDirection * moonDistance;

            moon = Instantiate(moonPrefab, moonPos, Quaternion.identity);
            moon.transform.localScale = Vector3.one * 0.5f;

            if (saturnPrefab != null)
            {
                Invoke(nameof(SpawnSaturn), saturnSpawnDelay);
            }
        }

        startRot = Quaternion.Euler(-90f, 0f, 0f);
        transform.position = startPos;
        transform.rotation = startRot;

        // animation curves (written with the help of AI)
        // slow lift off
        heightCurve = new AnimationCurve(
            new Keyframe(0f, 0f, 1f, 1f),
            new Keyframe(0.3f, 0.4f, 1.5f, 1.5f),
            new Keyframe(0.7f, 0.9f, 0.5f, 0.5f),
            new Keyframe(1f, 1f, 0f, 0f)
        );

        // starts slow and speeds up mid-flight
        speedCurve = new AnimationCurve(
            new Keyframe(0f, 0.3f, 0.5f, 0.5f),
            new Keyframe(0.5f, 0.7f, 1.5f, 1.5f),
            new Keyframe(1f, 1f, 0f, 0f)
        );

        baseX = startPos.x;
        targetX = baseX;
        DodgeHitbox();
    }
    
    void Update()
    {
        if (skyManager != null)
            skyManager.UpdateSky(elapsed);

        if (hasLanded) return;

        elapsed += Time.deltaTime;
        if (elapsed < liftOffDelay) return;

        FlightPath();
        ProcessDodge(Time.deltaTime);
        AsteroidSpawning();
        Roll();
        MoonProximity();
        MoonApproach();
    }
    
    // ---- FLIGHT PATH AND DODGING ----
    void FlightPath()
    {
        if (startMoonApproach || hasLanded) return;

        float t = Mathf.Clamp01((elapsed - liftOffDelay) / flightDuration);
        float yOffset = heightCurve.Evaluate(t) * (endPos.y - startPos.y);
        float tilt = Mathf.Clamp(-smoothXVelocity * tiltAngle, -tiltAngle, tiltAngle);
        Quaternion targetRot;
        float zOffset = transform.position.z;

        if (t < 0.55f)
        {
            transform.position = new Vector3(
                Mathf.SmoothDamp(transform.position.x, targetX, ref smoothXVelocity, 0.2f),
                startPos.y + yOffset,
                startPos.z
            );
            targetRot = Quaternion.Euler(-90f, 0f, tilt);
        }
        else
        {
            // transition into horizontal flight
            float transitionT = Mathf.InverseLerp(0.55f, 0.9f, t);
            targetRot = Quaternion.Slerp(Quaternion.Euler(-90f, 0f, tilt), Quaternion.Euler(0f, 0f, tilt), transitionT);

            float forwardEase = Mathf.SmoothStep(0f, 1f, transitionT);
            float zSpeed = Mathf.Lerp(0f, 10f, speedCurve.Evaluate(t)) * forwardEase;
            zOffset = transform.position.z + zSpeed * Time.deltaTime;

            transform.position = new Vector3(
                Mathf.SmoothDamp(transform.position.x, targetX, ref smoothXVelocity, 0.2f),
                startPos.y + yOffset,
                zOffset
            );
        }
        if (!doingRoll)
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * tiltSpeed);
    }

    // creates a spherical trigger hitbox
    void DodgeHitbox()
    {
        Transform existing = transform.Find("DodgeHitbox");
        if (existing != null)
        {
            hitboxObj = existing.gameObject;
            return;
        }
        hitboxObj = new GameObject("DodgeHitbox");
        hitboxObj.transform.parent = transform;
        hitboxObj.transform.localPosition = Vector3.zero;
        hitboxObj.transform.localRotation = Quaternion.identity;

        SphereCollider sc = hitboxObj.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = hitboxRadius;

        Rigidbody rb = hitboxObj.AddComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    // dir = +1 (right) or -1 (left)
    void StartDodge(int dir, float offset)
    {
        isDodging = true;
        dodgeTimer = 0f;
        targetX = Mathf.Clamp(transform.position.x + dir * offset, -10f, 10f);
        doingRoll = (Random.value < rollChance);
        if (doingRoll)
        {
            preRollRotation = transform.rotation;
            rollProgress = 0f;
            rollDirection = (Random.value > 0.5f) ? 1 : -1;
        }
    }

    void ProcessDodge(float dt)
    {
        if (!isDodging) return;
        dodgeTimer += dt;

        transform.position = new Vector3(
            Mathf.SmoothDamp(transform.position.x, targetX, ref smoothXVelocity, dodgeDuration * 0.3f),
            transform.position.y,
            transform.position.z
        );

        if (dodgeTimer >= dodgeDuration)
        {
            isDodging = false;
            doingRoll = false;
            targetX = baseX;
        }
    }

    void Roll()
    {
        if (!doingRoll) return;

        rollProgress += Time.deltaTime * rollSpeed;
        transform.rotation = preRollRotation * Quaternion.Euler(0f, 0f, rollDirection * Mathf.Lerp(0f, 360f, rollProgress));

        if (rollProgress >= 1f)
        {
            doingRoll = false;
        }
    }

    // ---- ASTEROIDS ----
    // called by AsteroidAnimator
    public void AsteroidTrigger(AsteroidAnimator asteroid)
    {
        if (startMoonApproach || hasLanded) return;
        if (Time.time - lastDodgeTime < dodgeCooldown) return;

        Vector3 approach = (transform.position - asteroid.transform.position).normalized;
        float dotRight = Vector3.Dot(approach, transform.right);
        bool preferRight = dotRight > 0f;
        StartDodge(preferRight ? 1 : -1, dodgeOffset);
        lastDodgeTime = Time.time;
    }

    void AsteroidSpawning()
    {
        if (startMoonApproach || hasLanded) return;
        if (elapsed < liftOffDelay + spawnDelay) return;
        spawnTimer += Time.deltaTime;
        if (spawnTimer < spawnRate) return;

        if (asteroidPrefab != null)
        {
            if (AsteroidAnimator.IncomingActiveCount < maxIncoming && Time.time - lastIncomingSpawnTime > spawnInterval)
            {
                SpawnAsteroid(true);
                lastIncomingSpawnTime = Time.time;
            }

            for (int i = 0; i < passingCount; i++)
                SpawnAsteroid(false);
        }

        spawnTimer = 0f;
    }

    void SpawnAsteroid(bool incoming)
    {
        if (asteroidPrefab == null) return;

        Vector3 offset = incoming
            ? new Vector3(Random.Range(-spawnOffsetRange.x, spawnOffsetRange.x),
                          Random.Range(-spawnOffsetRange.y, spawnOffsetRange.y),
                          spawnDistance)
            : new Vector3(Random.Range(-backgroundSpawnOffset.x, backgroundSpawnOffset.x),
                          Random.Range(-backgroundSpawnOffset.y, backgroundSpawnOffset.y),
                          spawnDistance + Random.Range(0f, backgroundSpawnOffset.z));

        GameObject newAst = Instantiate(asteroidPrefab, transform.position + offset, Random.rotation);
        AsteroidAnimator anim = newAst.GetComponent<AsteroidAnimator>();
        if (anim == null) return;

        anim.spaceship = transform;
        anim.incoming = incoming;
        anim.speed = incoming ? Random.Range(2f, 6f) : Random.Range(1f, 3f);

        if (!incoming)
            anim.passDirection = new Vector3(Random.value > 0.5f ? 1f : -1f, Random.Range(-0.2f, 0.2f), 0f);
    }

    // ---- MOON ----
    void MoonProximity()
    {
        if (startMoonApproach || moon == null || hasLanded) return;

        float distToMoon = Vector3.Distance(transform.position, moon.transform.position);
        if (distToMoon < 100f)
        {
            startMoonApproach = true;
            moonApproachTime = 0f;
            moonApproachStartPos = transform.position;
            float moonRadius = 75f * moon.transform.localScale.x;
            moonApproachTargetPos = moon.transform.position + Vector3.up * moonRadius;
            isDodging = false;
            doingRoll = false;
            startRoll();
        }
    }

    void startRoll()
    {
        doingRoll = true;
        preRollRotation = transform.rotation;
        rollProgress = 0f;
        rollDirection = (Random.value > 0.5f) ? 1 : -1;
        rollSpeed = 0.5f;
    }

    void MoonApproach()
    {
        if (!startMoonApproach || moon == null) return;

        moonApproachTime += Time.deltaTime;
        float t = Mathf.Clamp01(moonApproachTime / moonApproachDuration);
        float smoothT = Mathf.SmoothStep(0f, 1f, t);

        // curved path
        float curveHeight = 30f;
        Vector3 midPoint = (moonApproachStartPos + moonApproachTargetPos) / 2 + Vector3.up * curveHeight;

        Vector3 curvedPos = Vector3.Lerp(
            Vector3.Lerp(moonApproachStartPos, midPoint, smoothT),
            Vector3.Lerp(midPoint, moonApproachTargetPos, smoothT),
            smoothT
        );
        transform.position = curvedPos;

        if (!doingRoll)
        {
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, 0f);
            float levelingSpeed = Mathf.Lerp(0.5f, 3f, t);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * levelingSpeed);
        }

        // deploy landing gears during approach
        float deployTime = 0.4f;
        if (t >= deployTime && !gearsDeployed)
        {
            gearsDeployed = true;
            foreach (var gear in GetComponentsInChildren<LandingGear>())
                gear.Deploy();
        }

        if (t >= 1f - 0.01f)
        {
            startMoonApproach = false;
            hasLanded = true;
            transform.position = moonApproachTargetPos;
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
    }

    // ---- SATURN ----
    void SpawnSaturn()
    {
        if (saturnPrefab == null) return;

        saturnInstance = Instantiate(
            saturnPrefab,
            saturnPosition,
            Quaternion.Euler(saturnRotation)
        );
        saturnInstance.transform.localScale = new Vector3(50f, 50f, 50f);
    }
}