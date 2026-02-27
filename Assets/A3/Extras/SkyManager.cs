using UnityEngine;

public class SkyManager : MonoBehaviour
{
    [Range(0f, 1f)] public float startAtmosphere = 0.35f;
    [Range(0f, 1f)] public float endAtmosphere = 0.3f;
    public Color startGroundColor;
    public Color endGroundColor;
    public float transitionStart = 3f;
    public float transitionDuration = 5f;
    public Light sunLight;
    private Material skyboxInstance;

    void Start()
    {
        skyboxInstance = new Material(RenderSettings.skybox);
        RenderSettings.skybox = skyboxInstance;
        skyboxInstance.SetFloat("_AtmosphereThickness", startAtmosphere);
        skyboxInstance.SetColor("_GroundColor", startGroundColor);
    }

    public void UpdateSky(float elapsedTime)
    {
        if (elapsedTime < transitionStart) return;

        float t = Mathf.Clamp01((elapsedTime - transitionStart) / transitionDuration);
        float newAtmos = Mathf.Lerp(startAtmosphere, endAtmosphere, t);
        skyboxInstance.SetFloat("_AtmosphereThickness", newAtmos);
        Color newGround = Color.Lerp(startGroundColor, endGroundColor, t);
        skyboxInstance.SetColor("_GroundColor", newGround);

        // intensify sunlight
        if (sunLight != null)
            sunLight.intensity = Mathf.Lerp(1f, 1.2f, t);
    }
}