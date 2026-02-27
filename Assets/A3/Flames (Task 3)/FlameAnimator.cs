using UnityEngine;
using System.Collections.Generic;

public class FlameAnimator : MonoBehaviour
{
    public SpaceshipAnimator shipAnim;
    private Material flameMat;

    public float baseSpawnRate = 80f;
    public float cubeSpeed = 6.0f;
    public float cubeSize = 0.06f;
    public Color baseColor = new Color(1f, 0.5f, 0f, 0.8f);
    public Color tipColor = new Color(1f, 1f, 0f, 0.5f);
    private bool fadeOut = false;

    private float spawnTimer = 0f;
    private List<GameObject> cubes = new List<GameObject>();
    public float flameHeight = 10f;
    public float flameRadius = 0.2f;

    void Start()
    {
        var mr = GetComponent<MeshRenderer>();
        if (mr != null)
        {
            flameMat = new Material(mr.material);
            mr.material = flameMat;
        }
    }

    void Update()
    {
        if (shipAnim == null)
            shipAnim = GetComponentInParent<SpaceshipAnimator>();

        float t = Mathf.Clamp01((shipAnim.elapsed - shipAnim.liftOffDelay) / shipAnim.flightDuration);
        if (t >= 0.55f && !fadeOut)
        {
            foreach (var c in cubes)
                if (c != null) Destroy(c);
            cubes.Clear();
            fadeOut = true;
        }

        // spawn rate of cubes based on lift off
        float spawnMultiplier = 0f;
        if (t < 0.55f)
            spawnMultiplier = 1f; // full intensity
        else if (t < 0.9f)
            spawnMultiplier = Mathf.Lerp(1f, 0f, Mathf.InverseLerp(0.55f, 0.9f, t)); // fade out
        else
            spawnMultiplier = 0f;

        float currentSpawnRate = baseSpawnRate * spawnMultiplier;

        spawnTimer += Time.deltaTime * currentSpawnRate;
        while (spawnTimer >= 1f)
        {
            spawnTimer -= 1f;
            if (spawnMultiplier > 0f)
                SpawnCube();
        }

        // update cubes
        for (int i = cubes.Count - 1; i >= 0; i--)
        {
            GameObject c = cubes[i];
            if (c == null) { cubes.RemoveAt(i); continue; }
            c.transform.localPosition += Vector3.up * cubeSpeed * Time.deltaTime;

            // cubes match the colour of flame
            float cubeT = Mathf.Clamp01(c.transform.localPosition.y / flameHeight);
            Color col = Color.Lerp(baseColor, tipColor, cubeT);
            c.GetComponent<MeshRenderer>().material.color = col;
        }

        // shader intensity fading
        if (flameMat != null && shipAnim != null)
        {
            float targetIntensity = 1f;

            // reduce in space
            if (shipAnim.elapsed > shipAnim.liftOffDelay + 1.5f && !shipAnim.hasLanded)
            {
                targetIntensity = 0.3f;
            }
            // fade out completely on landing
            if (shipAnim.hasLanded)
            {
                targetIntensity = 0f;
            }

            float currentIntensity = flameMat.GetFloat("_Intensity");
            flameMat.SetFloat("_Intensity", Mathf.Lerp(currentIntensity, targetIntensity, Time.deltaTime * 2f));
            float targetAlpha = shipAnim.hasLanded ? 0f : 0.8f;
            float currentAlpha = flameMat.GetFloat("_Alpha");
            flameMat.SetFloat("_Alpha", Mathf.Lerp(currentAlpha, targetAlpha, Time.deltaTime * 2f));
        }
    }

    void SpawnCube()
    {
        GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(c.GetComponent<Collider>());

        c.transform.parent = transform;
        c.transform.localScale = Vector3.one * cubeSize;

        float angle = Random.Range(0f, Mathf.PI * 2f);
        float distance = flameRadius;
        float x = Mathf.Cos(angle) * distance;
        float y = Random.Range(0f, flameHeight);
        float z = Mathf.Sin(angle) * distance;

        c.transform.localPosition = new Vector3(x, y, z);

        var mr = c.GetComponent<MeshRenderer>();
        mr.material = new Material(Shader.Find("Standard"));
        mr.material.color = baseColor;
        cubes.Add(c);
    }
}