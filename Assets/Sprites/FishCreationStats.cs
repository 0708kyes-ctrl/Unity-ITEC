
using UnityEngine;
using UnityEngine.UI;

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

    // 입력값 저장
    public string fishName;
    public float moveSpeed;
    public float health;
    public float eatingInterval;
    public float reproductionChance;

    public bool TryGetStats()
    {
        fishName = nameInput.text.Trim();

        // 이름 검사
        if (string.IsNullOrEmpty(fishName))
        {
            Debug.LogWarning("물고기 이름을 입력해 주세요.");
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
        if (fishStorage != null)
        {
            foreach (Transform item in fishStorage)
            {
                if (string.Equals(
                    item.name,
                    fishName,
                    System.StringComparison.OrdinalIgnoreCase))
                {
                    Debug.LogWarning("이미 사용 중인 이름입니다.");
                    return false;
                }
            }
        }

        // 숫자 검사
        if (!float.TryParse(speedInput.text, out moveSpeed) ||
            moveSpeed <= 0f)
        {
            Debug.LogWarning("이동속도는 0보다 커야 합니다.");
            return false;
        }

        if (!float.TryParse(healthInput.text, out health) ||
            health <= 0f)
        {
            Debug.LogWarning("체력은 0보다 커야 합니다.");
            return false;
        }

        if (!float.TryParse(eatingSpeedInput.text, out eatingInterval) ||
            eatingInterval <= 0f)
        {
            Debug.LogWarning("먹는 속도는 0보다 커야 합니다.");
            return false;
        }

        float reproductionPercent;

        if (!float.TryParse(
            reproductionInput.text,
            out reproductionPercent) ||
            reproductionPercent < 0f ||
            reproductionPercent > 100f)
        {
            Debug.LogWarning("번식 확률은 0~100 사이로 입력해 주세요.");
            return false;
        }

        reproductionChance = reproductionPercent / 100f;

        Debug.Log("물고기 능력치 입력 확인 완료!");
        return true;
    }
}
