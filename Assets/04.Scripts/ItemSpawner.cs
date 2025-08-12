using UnityEngine;

[DisallowMultipleComponent]
public class ItemSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject[] prefabs = default;  
    [SerializeField, Min(0)] private int spawnCount = 10;     
    [SerializeField] private bool spawnOnStart = true;

    [Header("Area & Ground")]
    [SerializeField] private BoxCollider area = default;       
    [SerializeField] private LayerMask groundMask = default;    
    [SerializeField, Min(0f)] private float dropHeight = 50f;
    [SerializeField] private float yOffset = 0.05f;             

    private static readonly RaycastHit[] _hits = new RaycastHit[1];

    private void Start()
    {
        if (spawnOnStart)
            SpawnBatch(spawnCount);
    }

    private void OnValidate()
    {
        if (area == null) area = GetComponent<BoxCollider>();
        dropHeight = Mathf.Max(0f, dropHeight);
        yOffset = Mathf.Max(0f, yOffset);
        if (spawnCount < 0) spawnCount = 0;
    }

    public void SpawnBatch(int count)
    {
        if (!CanSpawn()) return;

        for (int i = 0; i < count; i++)
        {
            Vector3 randomPos = GetRandomPointInBox();
            if (TrySnapToGround(randomPos, out Vector3 spawnPos))
            {
                var prefab = prefabs[Random.Range(0, prefabs.Length)];
                Instantiate(prefab, spawnPos, Quaternion.identity);
            }
        }
    }

    private bool CanSpawn()
    {
        if (prefabs == null || prefabs.Length == 0)
        {
            Debug.LogWarning("[ItemSpawner] 스폰 실패: Prefabs 설정 확인.", this);
            return false;
        }
        if (area == null)
        {
            Debug.LogWarning("[ItemSpawner] 스폰 실패: BoxCollider(area) 설정 확인.", this);
            return false;
        }
        return true;
    }

    private Vector3 GetRandomPointInBox()
    {
        Bounds b = area.bounds;
        return new Vector3(
            Random.Range(b.min.x, b.max.x),
            Random.Range(b.min.y, b.max.y),
            Random.Range(b.min.z, b.max.z)
        );
    }

    private bool TrySnapToGround(Vector3 startPos, out Vector3 hitPos)
    {
        Vector3 rayStart = startPos + Vector3.up * dropHeight;
        int hitCount = Physics.RaycastNonAlloc(rayStart, Vector3.down, _hits, dropHeight * 2f, groundMask, QueryTriggerInteraction.Ignore);
        if (hitCount > 0)
        {
            hitPos = _hits[0].point + Vector3.up * yOffset;
            return true;
        }
        hitPos = startPos;
        return false;
    }
}