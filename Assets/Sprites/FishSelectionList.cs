
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class FishSelectionList : MonoBehaviour
{
    [Header("활동범위")]
    public Transform habitatContent;
    public Toggle habitatToggleTemplate;

    [Header("먹이")]
    public Transform foodContent;
    public Toggle foodToggleTemplate;

    [Header("천적")]
    public Transform enemyContent;
    public Toggle enemyToggleTemplate;

    [Header("Fish Storage")]
    public Transform fishStorage;

    [Header("선택된 항목")]
    public List<GameObject> selectedHabitats = new List<GameObject>();
    public List<GameObject> selectedFoods = new List<GameObject>();
    public List<GameObject> selectedEnemies = new List<GameObject>();

    void Start()
    {
        RefreshLists();
    }

    public void RefreshLists()
    {
        selectedHabitats.Clear();
        selectedFoods.Clear();
        selectedEnemies.Clear();

        ClearList(habitatContent, habitatToggleTemplate);
        ClearList(foodContent, foodToggleTemplate);
        ClearList(enemyContent, enemyToggleTemplate);

        LoadHabitats();
        LoadFoods();
        LoadEnemies();
    }

    void ClearList(Transform content, Toggle template)
    {
        if (content == null || template == null) return;

        foreach (Transform child in content)
        {
            if (child != template.transform)
                Destroy(child.gameObject);
        }

        template.gameObject.SetActive(false);
    }

    void LoadHabitats()
    {
        if (habitatContent == null || habitatToggleTemplate == null)
            return;

        GameObject[] habitats =
            GameObject.FindGameObjectsWithTag("Habitat");

        foreach (GameObject habitat in habitats)
        {
            CreateToggle(
                habitat,
                habitatContent,
                habitatToggleTemplate,
                selectedHabitats
            );
        }
    }

    void LoadFoods()
    {
        LoadFishStorageItems(
            foodContent,
            foodToggleTemplate,
            selectedFoods
        );
    }

    void LoadEnemies()
    {
        LoadFishStorageItems(
            enemyContent,
            enemyToggleTemplate,
            selectedEnemies
        );
    }

    void LoadFishStorageItems(
        Transform content,
        Toggle template,
        List<GameObject> selectedList)
    {
        if (fishStorage == null || content == null || template == null)
            return;

        foreach (Transform item in fishStorage)
        {
            CreateToggle(
                item.gameObject,
                content,
                template,
                selectedList
            );
        }
    }

    void CreateToggle(
        GameObject target,
        Transform content,
        Toggle template,
        List<GameObject> selectedList)
    {
        Toggle newToggle = Instantiate(template, content);

        newToggle.gameObject.SetActive(true);
        newToggle.isOn = false;

        TMP_Text tmpLabel =
            newToggle.GetComponentInChildren<TMP_Text>(true);

        if (tmpLabel != null)
        {
            tmpLabel.text = target.name;
        }
        else
        {
            Text normalLabel =
                newToggle.GetComponentInChildren<Text>(true);

            if (normalLabel != null)
                normalLabel.text = target.name;
        }

        newToggle.onValueChanged.AddListener((isOn) =>
        {
            if (isOn)
            {
                if (!selectedList.Contains(target))
                    selectedList.Add(target);
            }
            else
            {
                selectedList.Remove(target);
            }
        });
    }
}
