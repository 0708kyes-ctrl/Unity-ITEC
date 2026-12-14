
using UnityEngine;

public class FishStorageDeleter : MonoBehaviour
{
    public void DeleteSpawnedFish()
    {
        // 씬에 존재하는 모든 FishAI 찾기
        FishAI[] fishes = FindObjectsByType<FishAI>(
            FindObjectsSortMode.None
        );

        int deletedCount = 0;

        foreach (FishAI fish in fishes)
        {
            // Fish Storage 안에 보관된 원본은 제외
            if (fish.transform.IsChildOf(
                GameObject.Find("Fish Storage").transform))
            {
                continue;
            }

            Destroy(fish.gameObject);
            deletedCount++;
        }

        Debug.Log("소환된 물고기 " + deletedCount + "마리 삭제!");
    }
}