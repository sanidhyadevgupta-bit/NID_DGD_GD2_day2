using UnityEngine;
using System.Collections;

public class PaddleSizeController : MonoBehaviour
{
    //size settings
    public float growMultiplier = 1.5f;
    public float shrinkMultiplier = 0.6f;
    public float powerUpDuration = 10f;

    private Vector3 originalScale;
    private Coroutine sizeRoutine;

    void Start()
    {
        originalScale = transform.localScale;
    }

    public void ActivateGrow()
    {
        ApplySizeMultiplier(growMultiplier);
    }

    public void ActivateShrink()
    {
        ApplySizeMultiplier(shrinkMultiplier);
    }

    void ApplySizeMultiplier(float multiplier)
    {
        if (sizeRoutine != null)
        {
            StopCoroutine(sizeRoutine);
        }

        sizeRoutine = StartCoroutine(SizeRoutine(multiplier));
    }

    IEnumerator SizeRoutine(float multiplier)
    {
        transform.localScale = new Vector3(
            originalScale.x * multiplier,
            originalScale.y,
            originalScale.z
        );

        yield return new WaitForSeconds(powerUpDuration);

        transform.localScale = originalScale;
        sizeRoutine = null;
    }
}
