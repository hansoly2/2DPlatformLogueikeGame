using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DroppedItem : MonoBehaviour, INPCInteractable
{
    private Item itemData;
    private Box originBox;

    public void Initialize(Item item, Box box)
    {
        itemData = item;
        originBox = box;
        gameObject.name = item.name; 
        
        // [수정] 묘화의 만능 도구로 찾기!
        Transform nameObj = MyUtility.FindChildRecursive(transform, "ItemName"); // 텍스트 오브젝트 이름
        
        if (nameObj != null)
        {
            // 캔버스 안에 있으면 TextMeshProUGUI, 월드 텍스트면 TextMeshPro
            var textComp = nameObj.GetComponent<TMPro.TextMeshProUGUI>(); 
            if (textComp != null) textComp.text = item.name;
        }
        else
        {
            Debug.LogWarning("ItemName 오브젝트를 못 찾았어!");
        }
        
        // [추가] 이미지 교체 (나중에 리소스 폴더에서 불러오기)
        // Sprite icon = Resources.Load<Sprite>($"Icons/{item.id}"); 
        // if (icon != null) GetComponent<SpriteRenderer>().sprite = icon;
    }
    
    public InteractType GetInteractType() => InteractType.PickUp;

    public void Interact(Player player)
    {
        if (InventoryManager.Instance != null && itemData != null)
        {
            if (InventoryManager.Instance.PlayerInventory.Add(itemData))
            {
                ItemEffect.Instance.ApplyEffect(itemData);
                
                if(ItemInfoWindow.Instance!=null) ItemInfoWindow.Instance.HideInfo();
                if(originBox != null) originBox.OnItemPicked(gameObject);
                
                Destroy(gameObject);
            }
        }
    }

    // ✨ 3. 가까이 가면 정보창 띄우기
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && itemData != null)
        {
            // 캐릭터 위치에 따라 정보창 좌/우 결정
            bool isRight = other.transform.position.x > transform.position.x;
            if (ItemInfoWindow.Instance != null) 
                ItemInfoWindow.Instance.ShowInfo(itemData, isRight);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (ItemInfoWindow.Instance != null) ItemInfoWindow.Instance.HideInfo();
        }
    }
}