
using UnityEngine;
using UnityEngine.UI;
using System;

public class FishCreationStats : MonoBehaviour
{
    [Header("입력창")]
    public InputField nameInput;
    public InputField speedInput;
    public InputField healthInput;
    public InputField eatingSpeedInput;
    public InputField reproductionInput;

    [Header("Fish Storage")]
    public Transform fishStorage;

    [Header("입력값")]
    public string fishName;
    public float moveSpeed;
    public float health;
    public float eatingInterval;
    public float reproductionChance;

    // 입력값 검사 및 저장
    public bool TryGetStats()
    {
        if (nameInput == null ||
            speedInput == null ||
            healthInput == null ||
            eatingSpeedInput == null ||
            reproductionInput == null ||
            fishStorage == null)
        {
            Debug.LogError("필요한 오브젝트가 연결되지 않았습니다.");
            return false;
        }

        fishName = nameInput.text.Trim();

        // 이름 검사
        if (string.IsNullOrEmpty(fishName))
        {
            Debug.LogWarning("이름을 입력해 주세요.");
            return false;
        }

        foreach (char c in fishName)
        {
            if (!((c >= 'A' && c <= 'Z') ||
                  (c >= 'a' && c <= 'z')))
            {
                Debug.LogWarning("이름은 영어 알파벳만 사용할 수 있습니다.");
                return false;
            }
        }

        // 중복 이름 검사
        foreach (Transform item in fishStorage)
        {
            if (string.Equals(
                item.name,
                fishName,
                StringComparison.OrdinalIgnoreCase))
            {
                Debug.LogWarning("이미 사용 중인 이름입니다.");
                return false;
            }
        }

        // 이동속도
        if (!float.TryParse(speedInput.text, out moveSpeed) ||
            float.IsNaN(moveSpeed) ||
            float.IsInfinity(moveSpeed) ||
            moveSpeed <= 0f)
        {
            Debug.LogWarning("올바른 이동속도를 입력해 주세요.");
            return false;
        }

        // 체력
        if (!float.TryParse(healthInput.text, out health) ||
            float.IsNaN(health) ||
            float.IsInfinity(health) ||
            health <= 0f)
        {
            Debug.LogWarning("올바른 체력을 입력해 주세요.");
            return false;
        }

        // 먹는 간격
        if (!float.TryParse(
            eatingSpeedInput.text,
            out eatingInterval) ||
            float.IsNaN(eatingInterval) ||
            float.IsInfinity(eatingInterval) ||
            eatingInterval <= 0f)
        {
            Debug.LogWarning("먹는 간격은 0보다 커야 합니다.");
            return false;
        }

        // 번식 확률: 0~100%
        float reproductionPercent;

        if (!float.TryParse(
            reproductionInput.text,
            out reproductionPercent) ||
            float.IsNaN(reproductionPercent) ||
            float.IsInfinity(reproductionPercent) ||
            reproductionPercent < 0f ||
            reproductionPercent > 100f)
        {
            Debug.LogWarning("번식 확률은 0~100 사이여야 합니다.");
            return false;
        }

        // 백분율을 0~1로 변환
        reproductionChance = reproductionPercent / 100f;

        Debug.Log("능력치 검사 완료!");

        return true;
    }

    // 물고기에게 능력치 적용
    public bool ApplyStatsTo(GameObject fishObject)
    {
        if (!TryGetStats())
            return false;

        if (fishObject == null)
        {
            Debug.LogError("적용할 물고기가 없습니다.");
            return false;
        }

        FishAI fishAI = fishObject.GetComponent<FishAI>();

        if (fishAI == null)
        {
            Debug.LogError("물고기에서 FishAI를 찾을 수 없습니다.");
            return false;
        }

        // 이름 적용
        fishObject.name = fishName;

        // 능력치 적용
        fishAI.moveSpeed = moveSpeed;
        fishAI.health = health;
        fishAI.eatingInterval = eatingInterval;
        fishAI.reproductionChance = reproductionChance;

        // 체력 감소 비율
        fishAI.normalHealthLossPercent = 0.04f;
        fishAI.dangerHealthLossPercent = 0.15f;

        Debug.Log(fishName + " 능력치 적용 완료!");

        return true;
    }

    // 입력값 테스트
    public void CheckInputs()
    {
        if (TryGetStats())
        {
            Debug.Log(
                "이름: " + fishName +
                " / 이동속도: " + moveSpeed +
                " / 체력: " + health +
                " / 먹는 간격: " + eatingInterval +
                " / 번식 확률: " + reproductionChance
            );
        }
    }
}
