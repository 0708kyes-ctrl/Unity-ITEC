
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FishCreationSaver : MonoBehaviour
{
    [Header("물고기 원본")]
    public GameObject fishTemplate;
    public Transform fishStorage;

    [Header("제작 시스템")]
    public FishDrawingCanvas drawingCanvas;
    public FishCreationStats creationStats;
    public FishSelectionList selectionList;

    [Header("소환 버튼")]
    public Transform buttonContent;
    public Camera targetCamera;
    public float spawnZ = 0f;

    public void SaveFish()
    {
        Debug.Log("SaveFish 실행됨!");

        if (fishTemplate == null ||
            fishStorage == null ||
            drawingCanvas == null ||
            creationStats == null ||
            selectionList == null ||
            buttonContent == null)
        {
            Debug.LogError("FishCreationSaver의 Inspector 연결을 확인해 주세요.");
            return;
        }

        if (!creationStats.TryGetStats())
        {
            Debug.LogWarning("물고기 능력치 입력을 확인해 주세요.");
            return;
        }

        Sprite fishSprite = drawingCanvas.CreateFishSprite();

        if (fishSprite == null)
        {
            Debug.LogError("물고기 그림을 가져오지 못했습니다.");
            return;
        }

        GameObject newFish = Instantiate(fishTemplate);

        FishAI fishAI = newFish.GetComponent<FishAI>();

        if (fishAI == null)
        {
            Debug.LogError("Fish Template에 FishAI가 없습니다.");
            Destroy(newFish);
            return;
        }

        if (!creationStats.ApplyStatsTo(newFish))
        {
            Destroy(newFish);
            return;
        }

        SpriteRenderer spriteRenderer =
            newFish.GetComponentInChildren<SpriteRenderer>(true);

        if (spriteRenderer == null)
        {
            Debug.LogError("물고기에서 SpriteRenderer를 찾을 수 없습니다.");
            Destroy(newFish);
            return;
        }

        spriteRenderer.sprite = fishSprite;

        fishAI.habitats = selectionList.selectedHabitats.ToArray();
        fishAI.allowedFoods = selectionList.selectedFoods.ToArray();
        fishAI.allowedEnemies = selectionList.selectedEnemies.ToArray();
        fishAI.fishStorage = fishStorage;
        fishAI.fishPrefab = newFish;

        newFish.name = creationStats.fishName;

        newFish.transform.SetParent(fishStorage, false);
        newFish.SetActive(false);

        Debug.Log("물고기 저장 완료: " + newFish.name);

        CreateFishButton(newFish);

        Debug.Log(
            "버튼 생성 완료! 현재 Content 자식 개수: " +
            buttonContent.childCount
        );

        selectionList.RefreshLists();
    }

    void CreateFishButton(GameObject fish)
    {
        Debug.Log("버튼 생성 시작: " + fish.name);

        GameObject buttonObject = new GameObject(
            fish.name + "Button",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button),
            typeof(CenterObjectSpawner),
            typeof(LayoutElement)
        );

        buttonObject.transform.SetParent(buttonContent, false);

        RectTransform buttonRect =
            buttonObject.GetComponent<RectTransform>();

        buttonRect.sizeDelta = new Vector2(160f, 160f);

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = Color.white;

        Button button = buttonObject.GetComponent<Button>();

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.9f, 0.9f, 0.9f);
        colors.pressedColor = new Color(0.75f, 0.75f, 0.75f);
        button.colors = colors;

        LayoutElement layout =
            buttonObject.GetComponent<LayoutElement>();

        layout.preferredWidth = 160f;
        layout.preferredHeight = 160f;

        GameObject textObject = new GameObject(
            "Text (TMP)",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI)
        );

        textObject.transform.SetParent(buttonObject.transform, false);

        RectTransform textRect =
            textObject.GetComponent<RectTransform>();

        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(5f, 5f);
        textRect.offsetMax = new Vector2(-5f, -5f);

        TextMeshProUGUI tmpText =
            textObject.GetComponent<TextMeshProUGUI>();

        tmpText.text = fish.name;
        tmpText.color = Color.black;
        tmpText.fontSize = 24f;
        tmpText.alignment = TextAlignmentOptions.Center;
        tmpText.enableWordWrapping = true;
        tmpText.raycastTarget = false;

        CenterObjectSpawner spawner =
            buttonObject.GetComponent<CenterObjectSpawner>();

        spawner.spawnPrefab = fish;
        spawner.targetCamera =
            targetCamera != null ? targetCamera : Camera.main;
        spawner.spawnZ = spawnZ;

        button.onClick.AddListener(spawner.Spawn);

        Debug.Log("버튼 생성 완료: " + buttonObject.name);
    }
}
