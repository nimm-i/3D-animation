using UnityEngine;

public class CameraAnimator : MonoBehaviour
{
    public SpaceshipAnimator spaceshipAnimator;
    public Transform spaceship;

    // camera speed
    public float followSpeed = 2f;
    public float lookSpeed = 2f;

    // positioning
    public Vector3 startOffset = new Vector3(0f, 0.3f, -2f);
    public Vector3 endOffset = new Vector3(0f, 6f, -10f);
    private Vector3 startPosition = new Vector3(0.97f, 0.23f, -2.83f);
    private Quaternion liftOffRotation = Quaternion.Euler(-13.97f, -14.77f, 0.05f);
    public Vector3 flightOffset = new Vector3(0f, 5.5f, 0f);

    // lift off
    public float liftOffHold = 0f;
    public float riseDuration = 3f;
    public float transitionDuration = 3f;
    private float elapsed = 0f;

    // moon landing
    private bool landingCamActive = false;
    private bool landingCamDone = false;
    private float landingElapsed = 0f;

    public float sideMoveDuration = 3f;
    public float frontMoveDuration = 3f;

    public Vector3 behindOffset = new Vector3(0f, 6f, -10f);
    public Vector3 sideOffset = new Vector3(10f, 0f, -5f);
    public Vector3 frontOffset = new Vector3(5f, 0.5f, 5f);

    private Vector3 finalPosition = new Vector3(1.47f, 74.26f, 352.15f);
    private Vector3 finalRotation = new Vector3(6.49f, -154.16f, 1.64f);

    void Start()
    {
        if (spaceshipAnimator == null)
            spaceshipAnimator = FindObjectOfType<SpaceshipAnimator>();

        if (spaceshipAnimator != null)
            spaceship = spaceshipAnimator.transform;

        if (spaceship == null) return;

        transform.position = startPosition;
        transform.rotation = liftOffRotation;
    }

    void LateUpdate()
    {
        if (spaceship == null || spaceshipAnimator == null) return;
        if (landingCamDone)
        {
            transform.position = finalPosition;
            transform.rotation = Quaternion.Euler(finalRotation);
            return;
        }

        // start moon landing animation
        if (spaceshipAnimator.startMoonApproach && !landingCamActive && !landingCamDone)
        {
            landingCamActive = true;
            landingElapsed = 0f;
        }

        if (landingCamActive)
        {
            landingElapsed += Time.deltaTime;

            // moon landing phases
            (float duration, Vector3 offset)[] phases = new (float, Vector3)[]
            {
                (sideMoveDuration, sideOffset), // behind -> side
                (2f, sideOffset), // hold for 2 seconds
                (frontMoveDuration, frontOffset) // side -> front
            };

            float time = 0f;
            Vector3 startPos = behindOffset;
            bool inPhase = false;

            for (int i = 0; i < phases.Length; i++)
            {
                float phaseStart = time;
                float phaseEnd = time + phases[i].duration;
                if (landingElapsed >= phaseStart && landingElapsed < phaseEnd)
                {
                    inPhase = true;
                    float t = (landingElapsed - phaseStart) / phases[i].duration;
                    Vector3 targetPos = spaceship.position + Vector3.Lerp(startPos, phases[i].offset, t);
                    transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * 5f * Time.deltaTime);

                    Quaternion targetRot = Quaternion.LookRotation(spaceship.position - transform.position);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, lookSpeed * 5f * Time.deltaTime);
                    break;
                }
                time = phaseEnd;
                startPos = phases[i].offset;
            }

            // approach final position
            if (!inPhase)
            {
                Vector3 targetPos = finalPosition;
                transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);

                Quaternion targetRot = Quaternion.Euler(finalRotation);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, lookSpeed * Time.deltaTime);

                if (Vector3.Distance(transform.position, targetPos) < 0.01f && Quaternion.Angle(transform.rotation, targetRot) < 0.1f)
                {
                    landingCamActive = false;
                    landingCamDone = true;
                }
            }

            return;
        }
        LiftOff();
    }

    void LiftOff()
    {
        elapsed += Time.deltaTime;

        // before lift-off
        if (spaceshipAnimator.elapsed < spaceshipAnimator.liftOffDelay)
        {
            transform.position = startPosition;
            transform.rotation = liftOffRotation;
            return;
        }

        float liftOffProgress = spaceshipAnimator.elapsed - spaceshipAnimator.liftOffDelay;
        if (liftOffProgress < liftOffHold)
        {
            transform.position = startPosition;
            transform.rotation = liftOffRotation;
            return;
        }

        // rising up
        if (liftOffProgress < liftOffHold + riseDuration)
        {
            float tRise = Mathf.InverseLerp(0f, riseDuration, liftOffProgress - liftOffHold);
            Vector3 riseTarget = startPosition + new Vector3(0f, 4f, 0f);
            transform.position = Vector3.Lerp(startPosition, riseTarget, tRise);
            transform.rotation = liftOffRotation;
            return;
        }

        float t = Mathf.Clamp01((liftOffProgress - (liftOffHold + riseDuration)) / transitionDuration);
        Vector3 offset = Vector3.Lerp(startOffset, flightOffset, t);

        Vector3 targetPos = spaceship.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);

        Quaternion targetRot = Quaternion.LookRotation(spaceship.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, lookSpeed * Time.deltaTime);

        float dynamicLookSpeed = lookSpeed + t * 2f;
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, dynamicLookSpeed * Time.deltaTime);
    }
}