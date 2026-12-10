
using UnityEngine;

public class ObjectSpawnerUI : MonoBehaviour
{
    [Header("소환할 오브젝트")]
    public GameObject[] objectPrefabs;

    [Header("서식지")]
    public GameObject[] habitats;

    [Header("카메라")]
    public Camera mainCamera;

    // 버튼을 누르면 해당 번호의 오브젝트 소환
    public void SpawnObject(int index)
    {
        if (index < 0 || index >= objectPrefabs.Length)
        {
            Debug.LogWarning("잘못된 오브젝트 번호입니다.");
            return;
        }

        if (objectPrefabs[index] == null)
        {
            Debug.LogWarning("Prefab이 설정되지 않았습니다.");
            return;
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null) return;

        // 화면 정중앙의 월드 좌표 계산
        Vector3 center = mainCamera.ViewportToWorldPoint(
            new Vector3(0.5f, 0.5f, -mainCamera.transform.position.z)
        );

        center.z = 0f;

        // 오브젝트 소환
        GameObject newObject = Instantiate(
            objectPrefabs[index],
            center,
            Quaternion.identity
        );

        // FishAI가 있다면 서식지 설정
        FishAI fish = newObject.GetComponent<FishAI>();

        if (fish != null)
        {
            fish.habitats = habitats;
        }

        Debug.Log("오브젝트 소환 완료: " + newObject.name);
    }
}
