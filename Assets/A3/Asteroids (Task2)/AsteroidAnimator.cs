using UnityEngine;

public class AsteroidAnimator : MonoBehaviour
{
    public Transform spaceship;

    // animation path
    public bool incoming = true; // true = fly toward spaceship, false = pass by
    public float speed = 2f;
    public Vector3 passDirection = Vector3.right;

    // movement
    public float spinSpeed = 90f;
    public Vector3 spinAxis = Vector3.up;
    private Vector3 moveDirection;

    // lifecycle
    public float lifeDistance = 100f;
    private static int incomingActive = 0;

    void Start()
    {
        if (spaceship == null)
        {
            SpaceshipAnimator shipAnim = FindObjectOfType<SpaceshipAnimator>();
            if (shipAnim != null)
                spaceship = shipAnim.transform;
        }

        if (incoming && spaceship != null)
        {
            moveDirection = (spaceship.position - transform.position).normalized;
            incomingActive++;
        }
        else
        {
            moveDirection = passDirection.normalized;
        }

        transform.rotation = Random.rotation;
    }

    void Update()
    {
        if (spaceship == null)
        {
            transform.position += moveDirection * speed * Time.deltaTime;
        }
        else
        {
            // update moveDirection to current spaceship position
            if (incoming)
            {
                Vector3 toShip = (spaceship.position - transform.position);
                if (toShip.sqrMagnitude > 0.001f)
                    moveDirection = toShip.normalized;
            }
            transform.Rotate(spinAxis, spinSpeed * Time.deltaTime);
            transform.position += moveDirection * speed * Time.deltaTime;

            if ((transform.position - spaceship.position).magnitude > lifeDistance)
            {
                Cleanup();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        SpaceshipAnimator ship = other.GetComponentInParent<SpaceshipAnimator>();
        if (ship != null)
        {
            ship?.AsteroidTrigger(this);
        }
    }

    void OnDestroy()
    {
        if (incoming)
            incomingActive = Mathf.Max(0, incomingActive - 1);
    }

    void Cleanup()
    {
        if (incoming)
            incomingActive = Mathf.Max(0, incomingActive - 1);

        Destroy(gameObject);
    }
    public static int IncomingActiveCount => incomingActive;
}