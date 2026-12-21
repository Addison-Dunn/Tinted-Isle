using UnityEngine;

public class ExpandInventoryAnimation : MonoBehaviour
{
    [SerializeField] GameObject _arrowSprite;
    [SerializeField] GameObject _hotbarGO;
    [SerializeField] AnimationCurve _easing;
    [SerializeField] Vector3 _endPos;
    [SerializeField] Vector3 _startPos;
    [SerializeField] float _openDuration;
    [SerializeField] float _totalDistance;
    private Vector3 _targetPos;
    private Vector3 _startLerpPos;
    private float _startLerpRot;
    private bool _open;
    private float _lerpTime;

    public void OnClick(bool open)
    {
        _open = open;
        _lerpTime = 0;
        _startLerpPos = _hotbarGO.transform.localPosition;
        _startLerpRot = _arrowSprite.transform.localEulerAngles.z;
        _totalDistance = Mathf.Abs(_startPos.y - _endPos.y);
    }

    private void Update()
    {
        _targetPos = _open ? _endPos : _startPos;

        if (_hotbarGO.transform.localPosition != _targetPos)
        {
            float distance = Vector3.Distance(_startLerpPos, _targetPos);
            float distProgress = Mathf.Clamp01(distance / _totalDistance);
            float duration = _openDuration * distProgress;

            _lerpTime += Time.deltaTime;

            float progress = Mathf.Clamp01(_lerpTime / _openDuration);

            progress = _easing.Evaluate(progress);

            Vector3 pos = _hotbarGO.transform.localPosition;
            pos.y = Mathf.Lerp(_startLerpPos.y, _targetPos.y, progress);
            _hotbarGO.transform.localPosition = pos;

            float targetRotation = _open ? 180 : 0;
            Vector3 rotation = _arrowSprite.transform.localEulerAngles;
            rotation.z = Mathf.LerpAngle(_startLerpRot, targetRotation, progress);
            _arrowSprite.transform.localEulerAngles = rotation;
        }
    }
}
