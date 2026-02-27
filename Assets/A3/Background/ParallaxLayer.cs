using UnityEngine;
using System.Collections;

[ExecuteAlways]
[RequireComponent(typeof(Renderer))]
public class ParallaxLayer : MonoBehaviour
{
    [Range(0f, 0.1f)] public float scrollFactor = 0.01f; // how much the texture scrolls
    private Transform cam;
    private Vector3 previousCamPos;
    private Material mat;
    private Vector2 uvOffset;

    // fade
    public bool startVisible = true;
    public bool autoFadeIn = false;
    public float fadeDelay = 7.5f;
    public float fadeDuration = 3f;
    private float alpha = 1f;

    void Start()
    {
        cam = Camera.main.transform;
        previousCamPos = cam.position;

        mat = GetComponent<Renderer>().sharedMaterial;
        uvOffset = Vector2.zero;

        alpha = startVisible ? 1f : 0f;
        SetAlpha(alpha);

        if (autoFadeIn && !startVisible)
            StartCoroutine(AutoFade());
    }

    void LateUpdate()
    {
        if (cam == null || mat == null) return;

        Vector3 delta = cam.position - previousCamPos;
        uvOffset += new Vector2(delta.x, delta.y) * scrollFactor;

        uvOffset.x %= 1f;
        uvOffset.y %= 1f;
        mat.mainTextureOffset = uvOffset;

        previousCamPos = cam.position;
    }

    private IEnumerator AutoFade()
    {
        yield return new WaitForSeconds(fadeDelay);
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            SetAlpha(alpha);
            yield return null;
        }
        SetAlpha(1f);
    }

    private void SetAlpha(float a)
    {
        if (mat != null && mat.HasProperty("_Alpha"))
        {
            mat.SetFloat("_Alpha", a);
        }
    }

    public void StartFadeIn()
    {
        StartCoroutine(AutoFade());
    }
}