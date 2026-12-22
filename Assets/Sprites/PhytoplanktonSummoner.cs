
using UnityEngine;

public class PhytoplanktonSummoner : MonoBehaviour
{
    [Header("Fish Storage")]
    public Transform fishStorage;

    [Header("소환할 플랑크톤")]
    public GameObject phytoplanktonObject;

    [Header("Spawn Settings")]
    public float spawnInterval = 3f;

    [Range(0f, 1f)]
    public float spawnChance = 0.3f;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (fishStorage == null)
        {
            Debug.LogError("Fish Storage가 연결되지 않았습니다.");
            return;
        }

        if (phytoplanktonObject == null)
        {
            Debug.LogError("소환할 플랑크톤 원본이 연결되지 않았습니다.");
            return;
        }

        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer를 찾을 수 없습니다.");
            return;
        }

        InvokeRepeating(
            nameof(TrySpawnPhytoplankton),
            0f,
            spawnInterval
        );
    }

    void TrySpawnPhytoplankton()
    {
        // 소환 확률
        if (Random.value > spawnChance)
            return;

        // 원본 오브젝트가 Fish Storage 안에 있는지 확인
        if (phytoplanktonObject.transform.parent != fishStorage)
        {
            Debug.LogWarning("플랑크톤 원본이 Fish Storage 바로 아래에 있지 않습니다.");
            return;
        }

        // 객체의 실제 월드 영역
        Bounds bounds = spriteRenderer.bounds;

        // 랜덤 위치
        float randomX = Random.Range(
            bounds.min.x,
            bounds.max.x
        );

        float randomY = Random.Range(
            bounds.min.y,
            bounds.max.y
        );

        Vector3 spawnPosition = new Vector3(
            randomX,
            randomY,
            transform.position.z
        );

        // Fish Storage의 원본을 복제
        GameObject newPlankton = Instantiate(
            phytoplanktonObject,
            spawnPosition,
            Quaternion.identity
        );

        // 복제된 플랑크톤 활성화
        newPlankton.SetActive(true);

        // Fish Storage 밖으로 분리
        newPlankton.transform.SetParent(null);
    }
}
