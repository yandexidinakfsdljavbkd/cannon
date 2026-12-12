using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    public sealed class CannonController : MonoBehaviour
    {
        [SerializeField] private Transform _muzzle;
        [SerializeField] private TrajectoryRenderer _trajectory;
        [SerializeField] private GameObject _projectileTemplate;
        [SerializeField] private TargetSpawner _spawner;

        [Header("Управление")]
        [SerializeField, Min(0f)] private float _moveSpeed = 5f;
        [SerializeField, Min(0f)] private float _turnSpeed = 60f;

        [Header("Выстрел")]
        [SerializeField, Min(0f)] private float _muzzleSpeed = 35f;
        [SerializeField] private Vector2 _massRange = new Vector2(2f, 6f);
        [SerializeField] private Vector2 _radiusRange = new Vector2(0.1f, 0.2f);

        [Header("Следующий снаряд")]
        [SerializeField] private float _nextMass;
        [SerializeField] private float _nextRadius;

        private int _shots;

        private void Start()
        {
            RollNext();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null) Move(keyboard);

            Vector3 v0 = _muzzle.forward * _muzzleSpeed;
            _trajectory.Draw(_muzzle.position, v0, _nextMass, _nextRadius);

            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame) Fire(v0);
        }

        private void Move(Keyboard keyboard)
        {
            Vector3 move = Vector3.zero;
            if (keyboard.wKey.isPressed) move.z += 1f;
            if (keyboard.sKey.isPressed) move.z -= 1f;
            if (keyboard.dKey.isPressed) move.x += 1f;
            if (keyboard.aKey.isPressed) move.x -= 1f;
            transform.position += move.normalized * (_moveSpeed * Time.deltaTime);

            float turn = 0f;
            if (keyboard.eKey.isPressed) turn += 1f;
            if (keyboard.qKey.isPressed) turn -= 1f;
            transform.Rotate(0f, turn * _turnSpeed * Time.deltaTime, 0f, Space.World);
        }

        private void Fire(Vector3 initialVelocity)
        {
            GameObject core = Instantiate(_projectileTemplate, _muzzle.position, Quaternion.identity);
            core.SetActive(true);
            core.GetComponent<QuadraticDrag>().SetPhysicalParams(_nextMass, _nextRadius,
                _trajectory.DragCoefficient, _trajectory.AirDensity, _trajectory.Wind, initialVelocity);

            _trajectory.KeepAsPrevious();
            _shots++;
            RollNext();
        }

        private void RollNext()
        {
            _nextMass = Random.Range(_massRange.x, _massRange.y);
            _nextRadius = Random.Range(_radiusRange.x, _radiusRange.y);
        }

        private void OnGUI()
        {
            int hits = _spawner != null ? _spawner.Hits : 0;
            GUI.Label(new Rect(10, 10, 400, 70),
                $"Следующий снаряд: m = {_nextMass:F2} кг, r = {_nextRadius:F3} м\n" +
                $"Выстрелы: {_shots}   Попадания: {hits}");
        }
    }
}
