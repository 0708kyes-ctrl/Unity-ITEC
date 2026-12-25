using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Text;

public class PopulationManager : MonoBehaviour
{
    public TMP_Text populationText;

    private Dictionary<string, int> counts =
        new Dictionary<string, int>();

    void Awake()
    {
        RegisterSpecies("Mackerel");
        RegisterSpecies("Sardine");
        RegisterSpecies("Shark");
    }

    public void RegisterSpecies(string species)
    {
        if (!counts.ContainsKey(species))
        {
            counts.Add(species, 0);
        }

        UpdateDisplay();
    }

    public void AddCreature(string species)
    {
        RegisterSpecies(species);
        counts[species]++;
        UpdateDisplay();
    }

    public void RemoveCreature(string species)
    {
        if (counts.ContainsKey(species))
        {
            counts[species] =
                Mathf.Max(0, counts[species] - 1);
        }

        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (populationText == null)
            return;

        StringBuilder text = new StringBuilder();

        foreach (var item in counts)
        {
            text.AppendLine(
                item.Key + " : " + item.Value);
        }

        populationText.text = text.ToString();
    }
}