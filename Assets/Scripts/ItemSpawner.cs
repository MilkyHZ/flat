using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ItemSpawner : MonoBehaviour
{
    [SerializeField]
    private Item[] _obstaclePrefabs;
    [SerializeField]
    private float _spawnLineWidth = 15f;
    [SerializeField]
    private float _initialZPosition = 500f;

    [Header("Height Adjustment")]
    [SerializeField]
    private float _spawnYPosition = 0f;

    [Header("Speed & Difficulty Progression")]
    [SerializeField]
    private float _baseSpeed = 50f;
    [SerializeField]
    private float _speedIncreaseRate = 1f;
    [SerializeField]
    private float _maxSpeed = 120f;
    [SerializeField]
    private float _recoveryRate = 40f;

    [SerializeField]
    private float _spawnDelay = 1.5f;

    private float _currentSpeed;
    private float _origBaseSpeed;
    private List<Item> _activeObstacles = new();
    private PlayerAABBBody _cachedPlayer;
    private List<int> _laneBag = new();

    private void Start()
    {
        _currentSpeed = _baseSpeed;
        _origBaseSpeed = _baseSpeed;
        _cachedPlayer = FindFirstObjectByType<PlayerAABBBody>();
        InvokeRepeating(nameof(SpawnObstacle), 0.5f, _spawnDelay);
    }

    private void Update()
    {
        if (_baseSpeed < _maxSpeed)
        {
            _baseSpeed += _speedIncreaseRate * Time.deltaTime;
        }

        _currentSpeed = Mathf.MoveTowards(_currentSpeed, _baseSpeed, _recoveryRate * Time.deltaTime);

        for (int i = _activeObstacles.Count - 1; i >= 0; i--)
        {
            Item obstacle = _activeObstacles[i];

            if (obstacle == null || !obstacle.gameObject.activeSelf)
            {
                _activeObstacles.RemoveAt(i);
                continue;
            }

            obstacle.FakePosition.z -= _currentSpeed * Time.deltaTime;
        }

        _activeObstacles.Sort((a, b) => b.FakePosition.z.CompareTo(a.FakePosition.z));

        for (int i = 0; i < _activeObstacles.Count; i++)
        {
            _activeObstacles[i].SetSortingOrder(i);
        }
    }

    public void ApplyImpactSlowdown(float factor = 0.25f)
    {
        _currentSpeed = _baseSpeed * factor;
    }

    public void ResetSpeed()
    {
        _baseSpeed = _origBaseSpeed;
        _currentSpeed = _origBaseSpeed;
    }

    private int GetNextLaneIndex()
    {
        if (_laneBag.Count == 0)
        {
            _laneBag.AddRange(new int[] { 0, 1, 2 });

            for (int i = 0; i < _laneBag.Count; i++)
            {
                int temp = _laneBag[i];
                int randomIndex = Random.Range(i, _laneBag.Count);
                _laneBag[i] = _laneBag[randomIndex];
                _laneBag[randomIndex] = temp;
            }
        }

        int selectedLane = _laneBag[0];
        _laneBag.RemoveAt(0);
        return selectedLane;
    }

    private void SpawnObstacle()
    {
        if (_obstaclePrefabs == null || _obstaclePrefabs.Length == 0) return;

        float halfWidth = _spawnLineWidth / 2f;
        float[] laneXPositions = new float[3] { -halfWidth, 0f, halfWidth };

        int laneIndex = GetNextLaneIndex();
        float selectedX = laneXPositions[laneIndex];

        Vector3 spawnPos = new(selectedX, _spawnYPosition, _initialZPosition);
        Item prefab = _obstaclePrefabs[Random.Range(0, _obstaclePrefabs.Length)];

        Item newObstacle = GameplayFactory.I.GetEntity(prefab, Vector3.zero, Quaternion.identity);
        newObstacle.Init(_cachedPlayer, spawnPos);

        _activeObstacles.Add(newObstacle);
    }

    private void OnDrawGizmos()
    {
        FocalLength focal = FindFirstObjectByType<FocalLength>();
        float halfWidth = _spawnLineWidth / 2f;
        float[] laneXPositions = new float[3] { -halfWidth, 0f, halfWidth };

        Gizmos.color = Color.cyan;

        foreach (float laneX in laneXPositions)
        {
            Vector3 startPos = new(laneX, _spawnYPosition, _initialZPosition);
            Vector3 endPos = new(laneX, _spawnYPosition, 0f);

            if (focal != null)
            {
                Vector3 projectedStart = focal.ProjectToScreen(startPos);
                Vector3 projectedEnd = focal.ProjectToScreen(endPos);

                Gizmos.DrawLine(projectedStart, projectedEnd);
                Gizmos.DrawWireSphere(projectedStart, 0.3f);
            }
            else
            {
                Gizmos.DrawLine(startPos, endPos);
                Gizmos.DrawWireSphere(startPos, 0.5f);
            }
        }
    }
}