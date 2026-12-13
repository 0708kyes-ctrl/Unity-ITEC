
using UnityEngine;

public class CenterObjectSpawner : MonoBehaviour
{
    [Header("소환할 오브젝트")]
    public GameObject spawnPrefab;

    [Header("카메라")]
    public Camera targetCamera;

    [Header("소환 위치")]
    public float spawnZ = 0f;

    public void Spawn()
    {
        if (spawnPrefab == null)
        {
            Debug.LogError("소환할 오브젝트가 연결되지 않았습니다.");
            return;
        }

        if (targetCamera == null)
        {
            Debug.LogError("카메라가 연결되지 않았습니다.");
            return;
        }

        // 화면 중앙의 월드 좌표 계산
        float distance = Mathf.Abs(
            spawnZ - targetCamera.transform.position.z
        );

        Vector3 spawnPosition =
            targetCamera.ViewportToWorldPoint(
                new Vector3(0.5f, 0.5f, distance)
            );

        spawnPosition.z = spawnZ;

        // 비활성화된 원본을 복제
        GameObject newFish = Instantiate(
            spawnPrefab,
            spawnPosition,
            Quaternion.identity
        );

        // 복제된 물고기만 활성화
        newFish.SetActive(true);

        Debug.Log(spawnPrefab.name + " 소환 성공!");
    }
}
