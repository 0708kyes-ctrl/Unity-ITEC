
using UnityEngine;

public class CenterObjectSpawner : MonoBehaviour
{
    [Header("소환할 오브젝트")]
    public GameObject spawnPrefab;

    [Header("카메라")]
    public Camera targetCamera;

    public void Spawn()
    {
        // 프리팹 확인
        if (spawnPrefab == null)
        {
            Debug.LogWarning("소환할 프리팹이 설정되지 않았습니다.");
            return;
        }

        // 카메라 확인
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera == null)
        {
            Debug.LogWarning("카메라를 찾을 수 없습니다.");
            return;
        }

        // 화면 중앙의 월드 좌표 계산
        float distance = -targetCamera.transform.position.z;

        Vector3 spawnPosition =
            targetCamera.ViewportToWorldPoint(
                new Vector3(0.5f, 0.5f, distance)
            );

        spawnPosition.z = 0f;

        // 소환
        Instantiate(
            spawnPrefab,
            spawnPosition,
            Quaternion.identity
        );

        Debug.Log("오브젝트 소환 완료!");
    }
}
