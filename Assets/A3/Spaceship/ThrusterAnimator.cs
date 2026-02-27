using UnityEngine;

public class ThrusterAnimator : MonoBehaviour
{
    public float amplitude = 0.005f; // side to side movement
    public float frequency = 40f; // speed of vibration
    public float startDelay = 0f; // optional delay
    public SpaceshipAnimator shipAnim;

    private Vector3 initialPos;
    private float elapsed = 0f;

    void Start()
    {
        initialPos = transform.localPosition;

        if (shipAnim == null)
            shipAnim = GetComponentInParent<SpaceshipAnimator>();
    }

    void Update()
    {
        if (shipAnim == null) return;
        if (shipAnim.elapsed >= shipAnim.liftOffDelay) return;

        elapsed += Time.deltaTime;
        if (elapsed < startDelay) return;

        float offsetX = Mathf.Sin(elapsed * frequency) * amplitude;
        transform.localPosition = initialPos + new Vector3(offsetX, 0, 0);
    }
}