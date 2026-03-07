using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryItemSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI Components")]
    public Image itemImage;   // 아이템 아이콘 (ItemSlot1Image)
    public GameObject selectObj; // 선택 테두리 (ItemSlot1Select)

    private Item _item;

    public void SetItem(Item item)
    {
        _item = item;

        if (item != null)
        {
            // 아이템 있음: 이미지 켜고 그림 바꾸기
            itemImage.gameObject.SetActive(true);
            // itemImage.sprite = ... (나중에 연결)
            
            // 이름이나 다른 정보 필요하면 여기서 설정
        }
        else
        {
            // 아이템 없음: 이미지 끄기
            itemImage.gameObject.SetActive(false);
        }
        
        // 처음엔 선택 꺼두기
        selectObj.SetActive(false);
    }

    // 마우스 올렸을 때
    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("마우스 올라옴!");
        if (_item != null)
        {
            selectObj.SetActive(true); // ✨ 선택 효과 켜기!
            // 2. 정보창 띄우기
            if (UIInventory.Instance != null) 
            {
                UIInventory.Instance.ShowItemInfo(_item);
            }
            else 
            {
                Debug.LogError("UIInventory.Instance가 null임! Awake 확인해 봐!");
            }
        }
    }

    // 마우스 뗐을 때
    public void OnPointerExit(PointerEventData eventData)
    {
        selectObj.SetActive(false); // ✨ 선택 효과 끄기!
        UIInventory.Instance.HideItemInfo(); // 정보창 닫기
    }
}
