using System.Collections;
using UnityEngine;

public class AnimationCollection : MonoBehaviour
{
    [SerializeField] float _growEffectTime;
    [SerializeField] float _growShakeMag;
    [SerializeField] float _growShakeDur;
    [Header("Animation Curves")]
    [SerializeField] AnimationCurve _growEffectEasing;
    [SerializeField] AnimationCurve _growShakeEasing;
    [SerializeField] AnimationCurve _regressEffectEasing;

    public void ShakeEffect() => StartCoroutine(nameof(Shake));
    public void RegressEffect() => StartCoroutine(nameof(Regress));
    public void GrowEffect() => StartCoroutine(nameof(Grow));

    private IEnumerator Shake()
    {
        float elapsed = 0;
        Vector3 originalLocalPos = transform.localPosition;

        while (elapsed < _growShakeDur)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _growShakeDur;

            Vector2 randomOffset = Random.insideUnitCircle * (_growShakeMag * _growShakeEasing.Evaluate(t));

            Vector3 randomPos = new(randomOffset.x + originalLocalPos.x, randomOffset.y + originalLocalPos.y, originalLocalPos.z);
            transform.localPosition = randomPos;

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalLocalPos;
    }

    private IEnumerator Regress()
    {
        float elapsed = 0;
        while (elapsed < _growEffectTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _growEffectTime;
            t = _regressEffectEasing.Evaluate(t);
            transform.localScale = new Vector3(t, t, t);
            yield return null;
        }
    }

    private IEnumerator Grow()
    {
        float elapsed = 0;
        while (elapsed < _growEffectTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _growEffectTime;
            t = _growEffectEasing.Evaluate(t);
            transform.localScale = new Vector3(t, t, t);
            yield return null;
        }
    }
}
