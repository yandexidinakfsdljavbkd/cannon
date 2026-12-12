using System.Collections.Generic;
using UnityEngine;

namespace SimulationCourse
{
    public sealed class TargetSpawner : MonoBehaviour
    {
        [SerializeField] private Target _template;
        [SerializeField, Min(1)] private int _maxCount = 3;
        [SerializeField, Min(0.1f)] private float _interval = 2f;
        [SerializeField, Min(0f)] private float _lifetime = 15f;
        [SerializeField, Min(0f)] private float _areaHalfWidth = 15f;

        [Header("Параметры мишени")]
        [SerializeField] private Vector2 _massRange = new Vector2(1f, 5f);
        [SerializeField] private Vector2 _radiusRange = new Vector2(0.4f, 1f);
        [SerializeField] private Vector2 _speedRange = new Vector2(2f, 5f);

        private readonly List<Target> _alive = new List<Target>();
        private float _timer;

        public int Hits { get; private set; }

        private void Update()
        {
            _alive.RemoveAll(t => t == null);

            _timer += Time.deltaTime;
            if (_timer < _interval || _alive.Count >= _maxCount) return;

            _timer = 0f;
            Spawn();
        }

        private void Spawn()
        {
            float side = Random.value < 0.5f ? -1f : 1f;
            Vector3 position = transform.position - transform.right * (side * _areaHalfWidth);
            Vector3 velocity = transform.right * (side * Random.Range(_speedRange.x, _speedRange.y));

            Target target = Instantiate(_template, position, _template.transform.rotation);
            target.gameObject.SetActive(true);
            target.Init(this, Random.Range(_massRange.x, _massRange.y), Random.Range(_radiusRange.x, _radiusRange.y), velocity);
            Destroy(target.gameObject, _lifetime);
            _alive.Add(target);
        }

        public void RegisterHit()
        {
            Hits++;
        }
    }
}
