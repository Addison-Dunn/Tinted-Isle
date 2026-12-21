using System.Collections;
using UnityEngine;

public class PlantAnimations : MonoBehaviour
{
    public float growEffectTime;
    public float growShakeMag;
    public float growShakeDur;
    [Header("Animation Curves")]
    [SerializeField] AnimationCurve growEffectEasing;
    [SerializeField] AnimationCurve growShakeEasing;
    [SerializeField] AnimationCurve regressEffectEasing;

    public IEnumerator Shake()
    {
        float elapsed = 0;
        Vector3 originalLocalPos = transform.localPosition;

        while (elapsed < growShakeDur)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / growShakeDur;

            Vector2 randomOffset = Random.insideUnitCircle * (growShakeMag * growShakeEasing.Evaluate(t));

            Vector3 randomPos = new(randomOffset.x + originalLocalPos.x, randomOffset.y + originalLocalPos.y, originalLocalPos.z);
            transform.localPosition = randomPos;

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalLocalPos;
    }

    public IEnumerator RegressEffect()
    {
        float elapsed = 0;
        while (elapsed < growEffectTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / growEffectTime;
            t = regressEffectEasing.Evaluate(t);
            transform.localScale = new Vector3(t, t, t);
            yield return null;
        }
    }

    public IEnumerator GrowEffect()
    {
        float elapsed = 0;
        while (elapsed < growEffectTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / growEffectTime;
            t = growEffectEasing.Evaluate(t);
            transform.localScale = new Vector3(t, t, t);
            yield return null;
        }
    }
}
