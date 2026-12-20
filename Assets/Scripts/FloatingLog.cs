using UnityEngine;

public class FloatingLog : MonoBehaviour
{
    [Header("Tilt")]
    [SerializeField] private float _maxTilt = 15f;
    [SerializeField] private float _tiltDuration = 1.5f;

    private int _currentCorner = -1;
    private int _previousCorner = -1;

    private Vector3 _baseEuler;
    private float _timer;

    private void Start()
    {
        _baseEuler = transform.localEulerAngles;
        PickNextCorner();
        _timer = 0f;
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        float t = Mathf.Clamp01(_timer / _tiltDuration);
        float phase = Mathf.Sin(t * Mathf.PI);
        float tilt = _maxTilt * phase;

        Vector2 axis = CornerToTiltAxis(_currentCorner);
        transform.localEulerAngles = _baseEuler + new Vector3(axis.x * tilt, 0f, axis.y * tilt);

        if (_timer >= _tiltDuration)
        {
            _timer = 0f;
            transform.localEulerAngles = _baseEuler;
            PickNextCorner();
        }
    }

    private void PickNextCorner()
    {
        int next = _currentCorner;
        while (next == _currentCorner || next == _previousCorner)
            next = Random.Range(0, 4);

        _previousCorner = _currentCorner;
        _currentCorner = next;
    }

    private Vector2 CornerToTiltAxis(int corner)
    {
        switch (corner)
        {
            case 0: return new Vector2(1f, 1f);
            case 1: return new Vector2(1f, -1f);
            case 2: return new Vector2(-1f, 1f);
            default: return new Vector2(-1f, -1f);
        }
    }
}
