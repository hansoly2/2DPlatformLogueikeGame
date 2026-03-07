using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemSlot : MonoBehaviour, INPCInteractable
{
    [Header("Item Data")]
    public Item currentItem;       // 현재 이 오브젝트가 가진 아이템 데이터
    public int price = 500;        // 상점일 경우 가격
    public bool isShopItem = true; // 상점 템인지(구매), 필드 템인지(줍기) 구분

    [Header("UI Reference (Prefab 내부)")]
    public GameObject priceObject;    // 거치대 아래 가격표 (필드 드랍일 땐 꺼짐)
    public TextMeshPro priceText;     // 가격 텍스트
    public GameObject interactPrompt; // "F 구매하기/줍기" 가이드 UI

    private void Start()
    {
        // 초기 세팅
        if (currentItem != null) SetItem(currentItem, price, isShopItem);
        
        // 가이드는 처음에 꺼두기
        if (interactPrompt != null) interactPrompt.SetActive(false);
    }
    
    public InteractType GetInteractType()
    {
        return isShopItem ? InteractType.Buy : InteractType.PickUp;
    }

    // 아이템 데이터를 주입하는 함수 (리롤 기계나 드랍 매니저가 호출)
    public void SetItem(Item item, int newPrice, bool shopMode)
    {
        currentItem = item;
        price = newPrice;
        isShopItem = shopMode;

        if (priceObject != null)
        {
            priceObject.SetActive(isShopItem); // 상점일 때만 가격표 표시
            if (isShopItem) priceText.text = $"{price}G";
        }

        // 아이템 스프라이트 변경 로직이 필요하면 여기에 추가!
    }

    // 묘화가 말한 "가까이 가면 정보창 띄우기"
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && currentItem != null)
        {
            // 1. 캐릭터가 오른쪽에 있는지 확인
            bool isCharacterOnRight = collision.transform.position.x > transform.position.x;
            
            // 2. [중요] 묘화가 말한 독립적인 정보창 스크립트 호출!
            if (ItemInfoWindow.Instance != null)
            {
                ItemInfoWindow.Instance.ShowInfo(currentItem, isCharacterOnRight);
            }

            // 3. F키 가이드 텍스트 변경
            if (interactPrompt != null)
            {
                var tmp = interactPrompt.GetComponentInChildren<TextMeshPro>();
                if (tmp != null) 
                    tmp.text = isShopItem ? $"F 구매하기 ({price}G)" : "F 줍기";
                interactPrompt.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // 정보창이랑 가이드 끄기
            if (ItemInfoWindow.Instance != null) ItemInfoWindow.Instance.HideInfo();
            if (interactPrompt != null) interactPrompt.SetActive(false);
        }
    }

    // F키 눌렀을 때 실행 (NPCInteract에서 호출됨)
    public void Interact(Player player)
    {
        if (currentItem == null) return;

        // 구매 모드일 때 돈 체크
        if (isShopItem && player.ResourseManager.Money < price)
        {
            Debug.Log("묘화야, 돈이 부족해! 😭");
            return;
        }

        // 인벤토리에 추가 시도
        if (InventoryManager.Instance.PlayerInventory.Add(currentItem))
        {
            if (isShopItem) player.ResourseManager.ChangeMoney(-price); // 돈 차감
            
            ItemEffect.Instance.ApplyEffect(currentItem); // 효과 적용
            
            // 정보창 끄고 오브젝트 제거 (혹은 SetItem(null))
            if (ItemInfoWindow.Instance != null) ItemInfoWindow.Instance.HideInfo();
            Destroy(gameObject); 
            
            Debug.Log($"{currentItem.name} 획득 완료! ♥");
        }
    }
}
