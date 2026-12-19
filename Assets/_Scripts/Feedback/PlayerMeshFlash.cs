using System.Collections;
using UnityEngine;

public class PlayerMeshFlash : MonoBehaviour
{
    public Renderer targetRenderer;
    public Color flashColor = Color.white;
    public float flashDuration = 0.1f;
    private Color originalColor;

    private void Start()
    {
        if (targetRenderer == null) return;

        if (targetRenderer.material.HasProperty("_BaseColor"))
        {
            originalColor = targetRenderer.material.GetColor("_BaseColor");
        }
        else if (targetRenderer.material.HasProperty("_Color"))
        {
            originalColor = targetRenderer.material.color;
        }
    }

    public void Flash()
    {
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        if (targetRenderer == null) yield break;

        if (targetRenderer.material.HasProperty("_BaseColor"))
        {
            targetRenderer.material.SetColor("_BaseColor", flashColor);
        }
        else if (targetRenderer.material.HasProperty("_Color"))
        {
            targetRenderer.material.color = flashColor;
        }

        yield return new WaitForSeconds(flashDuration);

        if (targetRenderer.material.HasProperty("_BaseColor"))
        {
            targetRenderer.material.SetColor("_BaseColor", originalColor);
        }
        else if (targetRenderer.material.HasProperty("_Color"))
        {
            targetRenderer.material.color = originalColor;
        }
    }
}
