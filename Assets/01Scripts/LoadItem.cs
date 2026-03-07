using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEditor.Progress;


[System.Serializable]
public class ItemDataList
{
    public List<Item> items;
}

public class LoadItem : MonoBehaviour
{
    public string jsonFileName = "Item.Json";
    public List<Item> allItem = new List<Item>();
    public static LoadItem Instance;

    private void Awake()
    {
        if (Instance == null) Instance = this;

        LoadItemsFromJson();
    }

    private void LoadItemsFromJson()
    {
        string path = Path.Combine(Application.streamingAssetsPath, jsonFileName);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            ItemDataList itemList = JsonUtility.FromJson<ItemDataList>(json);
            allItem = itemList.items;
            Debug.Log($"불러온 아이템 수: {allItem.Count}");
        }
        else
        {
            Debug.LogError("아이템 JSON 파일이 없습니다: " + path);
        }
    }

    public List<Item> GetRandomUniqueItems(int count)
    {
        List<Item> selectedItems = new List<Item>();
        List<Item> commonItems = allItem.FindAll(i => i.grade == Grade.Common);
        List<Item> rareItems = allItem.FindAll(i => i.grade == Grade.Rare);
        List<Item> uniqueItems = allItem.FindAll(i => i.grade == Grade.Unique);
        List<Item> legendaryItems = allItem.FindAll(i => i.grade == Grade.Legendary);

        int safetyLimit = 1000;
        while (selectedItems.Count < count && safetyLimit-- > 0)
        {
            float roll = Random.Range(0f, 1f);

            List<Item> pool = null;
            if (roll < 0.4f) pool = commonItems;         // 40%
            else if (roll < 0.7f) pool = rareItems;      // +30%
            else if (roll < 0.9f) pool = uniqueItems;    // +20%
            else pool = legendaryItems;                  // +10%

            if (pool.Count == 0) continue;

            Item candidate = pool[Random.Range(0, pool.Count)];
            if (!selectedItems.Contains(candidate))
                selectedItems.Add(candidate);
        }

        if (selectedItems.Count < count)
            Debug.LogWarning("중복 방지로 인해 원하는 수량을 다 뽑지 못했습니다!");

        return selectedItems;
    }


}
