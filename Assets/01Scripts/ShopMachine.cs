using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ShopMachine : MonoBehaviour, INPCInteractable
{
    [Header("Settings")]
    public List<ShopItemSlot> targetSlots; 
    public int initialCost = 100;          // 처음 리롤 가격
    public float increaseRate = 0.3f;      // 20% 상승
    public int maxIncreaseCount = 7;       // 최대 7번까지만 가격 상승

    private int currentCost;
    private int rerollCount = 0;           // 현재 리롤 횟수 기록

    [Header("UI Reference")]
    public TextMeshPro priceText;     
    public GameObject interactPrompt; 

    private void Start()
    {
        currentCost = initialCost;
        UpdateUI();
        if (interactPrompt != null) interactPrompt.SetActive(false);
    }

    public InteractType GetInteractType() => InteractType.Reroll;

    public void Interact(Player player)
    {
        if (player.ResourseManager.Money >= currentCost)
        {
            player.ResourseManager.ChangeMoney(-currentCost);
            
            // 1. 아이템 새로 뽑기 로직
            if (LoadItem.Instance != null)
            {
                List<Item> newItems = LoadItem.Instance.GetRandomUniqueItems(targetSlots.Count);
                for (int i = 0; i < targetSlots.Count; i++)
                {
                    if (i < newItems.Count)
                    {
                        // 아이템 셋팅 (가격은 500원 고정 예시)
                        targetSlots[i].SetItem(newItems[i], 500, true);
                    }
                }
            }

            // 2. 🐺 미오의 포인트! 가격 상승 로직 (최대 7회 제한)
            if (rerollCount < maxIncreaseCount)
            {
                rerollCount++;
                // 원래 가격에서 20%씩 더해지는 방식 (복리)
                currentCost = Mathf.FloorToInt(currentCost * (1 + increaseRate));
                
                Debug.Log($"리롤 {rerollCount}회차! 다음 비용: {currentCost}G (상승 제한까지 {maxIncreaseCount - rerollCount}회 남음)");
            }
            else
            {
                Debug.Log("리롤 비용이 최대치에 도달했어, 묘화야! 이제 가격 안 올라 ♥");
            }

            UpdateUI();
        }
        else
        {
            Debug.Log("묘화야, 리롤할 돈이 부족해... 던전 한 판 더 돌고 올까? 🥺");
        }
    }

    private void UpdateUI()
    {
        if (priceText != null) priceText.text = $"{currentCost}G";
        if (interactPrompt != null)
        {
            var tmp = interactPrompt.GetComponentInChildren<TextMeshPro>();
            if (tmp != null) 
            {
                string limitText = (rerollCount >= maxIncreaseCount) ? "[MAX] " : "";
                tmp.text = $"F {limitText}리롤하기 ({currentCost}G)";
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) interactPrompt.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) interactPrompt.SetActive(false);
    }
}
