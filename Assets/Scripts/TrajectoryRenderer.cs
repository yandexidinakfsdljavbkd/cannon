using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(LineRenderer))]
    public sealed class TrajectoryRenderer : MonoBehaviour
    {
        [Header("Отрисовка")]
        [SerializeField, Min(2)] private int _pointsCount = 400;
        [SerializeField, Min(0.001f)] private float _widthLine = 0.05f;
        [SerializeField] private Color _color = Color.white;
        [SerializeField] private Color _previousColor = new Color(0.25f, 0.25f, 0.25f, 0.6f);

        [Header("Физика воздуха")]
        [SerializeField] private float _dragCoefficient = 0.47f;
        [SerializeField] private float _airDensity = 1.225f;
        [SerializeField] private Vector3 _wind = Vector3.zero;

        private LineRenderer _line;
        private LineRenderer _previousLine;
        private Vector3[] _points;

        public float DragCoefficient => _dragCoefficient;
        public float AirDensity => _airDensity;
        public Vector3 Wind => _wind;

        private void Awake()
        {
            var material = new Material(Shader.Find("Sprites/Default"));

            _line = GetComponent<LineRenderer>();
            Setup(_line, material, _color);

            _previousLine = new GameObject("PreviousTrajectory").AddComponent<LineRenderer>();
            _previousLine.transform.SetParent(transform, false);
            Setup(_previousLine, material, _previousColor);
            _previousLine.positionCount = 0;

            _points = new Vector3[_pointsCount];
        }

        private void Setup(LineRenderer line, Material material, Color color)
        {
            line.useWorldSpace = true;
            line.startWidth = _widthLine;
            line.endWidth = _widthLine;
            line.sharedMaterial = material;
            line.startColor = color;
            line.endColor = color;
        }

        public void KeepAsPrevious()
        {
            _previousLine.positionCount = _line.positionCount;
            _previousLine.SetPositions(_points);
        }

        public Vector3 Draw(Vector3 startPosition, Vector3 startVelocity, float mass, float radius)
        {
            float dt = Time.fixedDeltaTime;
            float area = Mathf.PI * radius * radius;
            Vector3 p = startPosition;
            Vector3 v = startVelocity;
            int count = 0;

            while (count < _pointsCount)
            {
                _points[count++] = p;

                Vector3 vRel = v - _wind;
                float speed = vRel.magnitude;
                Vector3 drag = speed > 1e-6f
                    ? (-0.5f * _airDensity * _dragCoefficient * area * speed) * vRel
                    : Vector3.zero;

                v += (Physics.gravity + drag / mass) * dt;
                Vector3 step = v * dt;

                if (Physics.SphereCast(p, radius, step.normalized, out RaycastHit hit, step.magnitude,
                        ~0, QueryTriggerInteraction.Ignore))
                {
                    if (count == _pointsCount) count--;
                    _points[count++] = p + step.normalized * hit.distance;
                    break;
                }

                p += step;
            }

            _line.positionCount = count;
            _line.SetPositions(_points);
            return _points[count - 1];
        }
    }
}
