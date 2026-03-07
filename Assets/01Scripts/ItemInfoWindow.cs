using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ItemInfoWindow : MonoBehaviour
{
    public static ItemInfoWindow Instance;
    
    [Header("UI Conponenets")]
    public TextMeshProUGUI itemName;
    public TextMeshProUGUI itemGrade;
    public TextMeshProUGUI itemDesc;
    public TextMeshProUGUI itemStats;
    public TextMeshProUGUI itemTrait;

    private RectTransform rectTransform;
    
    private void Awake()
    {
        Instance = this;
        rectTransform = GetComponent<RectTransform>();
        gameObject.SetActive(false);
    }

    public void ShowInfo(Item item, bool isCharaterOnRight)
    {
        itemName.text = item.name;
        itemGrade.text = item.grade.ToString();
        itemDesc.text = item.effect;
        itemTrait.text = item.traits.ToString();

        string stats = "";
        if (item.attack > 0) stats += $"공격력 +{item.attack}\n";
        if (item.hp > 0) stats += $"체력 +{item.hp}\n";
        if (item.attackSpeed > 0) stats += $"공격속도 +{item.attackSpeed}%\n";
        if (item.moveSpeed > 0) stats += $"이동속도 +{item.moveSpeed}%\n";
        if (item.cooldownReduction > 0) stats += $"쿨타임 감소 +{item.cooldownReduction}%\n";
        itemStats.text = stats;

        if (isCharaterOnRight)
        {
            rectTransform.pivot = new Vector2(0, 0.5f);
            rectTransform.anchoredPosition = new Vector2(-650f, 0);
        }
        else
        {
            rectTransform.pivot = new Vector2(1, 0.5f);
            rectTransform.anchoredPosition = new Vector2(650f, 0);
        }
        
        gameObject.SetActive(true);
    }
    
    public void HideInfo() => gameObject.SetActive(false);
}
