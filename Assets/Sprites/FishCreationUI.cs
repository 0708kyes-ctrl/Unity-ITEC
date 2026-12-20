
using UnityEngine;

public class FishCreationUI : MonoBehaviour
{
    [Header("물고기 제작 창")]
    public GameObject fishCreationPanel;

    // 제작 창 열기
    public void OpenPanel()
    {
        fishCreationPanel.SetActive(true);
    }

    // 제작 창 닫기
    public void ClosePanel()
    {
        fishCreationPanel.SetActive(false);
    }
}
