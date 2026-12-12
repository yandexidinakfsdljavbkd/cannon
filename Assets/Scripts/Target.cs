using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Target : MonoBehaviour
    {
        [SerializeField] private Color _hitColor = Color.red;

        private TargetSpawner _spawner;
        private Rigidbody _rb;
        private bool _isHit;

        public void Init(TargetSpawner spawner, float mass, float radius, Vector3 velocity)
        {
            _spawner = spawner;
            _rb = GetComponent<Rigidbody>();

            transform.localScale = Vector3.one * (2f * radius);
            _rb.mass = mass;
            _rb.useGravity = false;
            _rb.linearDamping = 0f;
            _rb.angularDamping = 0f;
            _rb.linearVelocity = velocity;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (_isHit || collision.rigidbody == null || !collision.rigidbody.TryGetComponent<QuadraticDrag>(out _)) return;

            _isHit = true;
            _rb.useGravity = true;
            foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.material.color = _hitColor;
            _spawner.RegisterHit();
        }
    }
}
