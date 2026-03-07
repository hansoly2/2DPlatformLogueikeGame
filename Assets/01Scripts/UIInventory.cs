using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class UIInventory : MonoBehaviour
{
    public static UIInventory Instance;
    
    public GameObject inventoryPanel;
    public List<GameObject> slots; 
    public TextMeshProUGUI selectedItemName;
    
    [Header("Item Info UI")]
    public GameObject infoPanel; // 오른쪽 정보창 전체
    public TextMeshProUGUI infoName;
    public TextMeshProUGUI infoGrade; // 등급 텍스트
    public TextMeshProUGUI infoDesc;
    public TextMeshProUGUI infoStat;  // 스탯 텍스트
    public TextMeshProUGUI infoTrait1_Name;
    public TextMeshProUGUI infoTrait1_Desc;
    public TextMeshProUGUI infoTrait2_Name;
    public TextMeshProUGUI infoTrait2_Desc;
    // (등급, 능력치 등 더 있으면 추가)
    
    private Dictionary<string, string> traitDescDict = new Dictionary<string, string>()
    {
        { "독살", "적에게 중독을 부여하면 공격력이 증가합니다." },
        { "가보", "보호막을 얻을 때마다 주변에 피해를 줍니다." },
        { "신속", "공격 속도와 이동 속도가 증가합니다." },
        { "절대영도", "적을 빙결시키면 추가 피해를 입힙니다." },
        // ... 필요한 만큼 추가 ...
    };
    
    private void Update()
    {
        Instance = this;
        // I 키 누르면 껐다 켰다 (Toggle)
        if (Input.GetKeyDown(KeyCode.I))
        {
            bool isActive = inventoryPanel.activeSelf;
            inventoryPanel.SetActive(!isActive);
        }
    }

    // [중요] 켜질 때 구독, 꺼질 때 취소
    private void OnEnable()
    {
        // 1. 매니저 이벤트 구독 (아이템 바뀌면 UpdateUI 실행해라!)
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnInventoryChanged += UpdateUI;
            UpdateUI(); // 켜지자마자 한 번 그려주기
        }
    }

    private void OnDisable()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnInventoryChanged -= UpdateUI;
        }
    }

    public void UpdateUI()
    {
        if (InventoryManager.Instance == null) return;
        List<Item> myItems = InventoryManager.Instance.PlayerInventory.Items;

        for (int i = 0; i < slots.Count; i++)
        {
            // 슬롯에 붙어있는 스크립트 가져오기
            InventoryItemSlot slotScript = slots[i].GetComponent<InventoryItemSlot>();

            if (i < myItems.Count) // 아이템 있음
            {
                Item item = myItems[i];
                slots[i].SetActive(true);
                
                // [중요!] 스크립트한테 아이템 정보 넘겨주기
                if (slotScript != null)
                {
                    slotScript.SetItem(item); 
                }
            }
            else // 아이템 없음
            {
                // 빈 슬롯 처리
                if (slotScript != null)
                {
                    slotScript.SetItem(null); // 비우기
                }
                // slots[i].SetActive(false); // (선택 사항)
            }
        }
    }
    
    public void ShowItemInfo(Item item)
    {
        infoPanel.SetActive(true);
        infoName.text = item.name;
        infoDesc.text = item.effect; // 설명
        // (등급에 따라 색깔 바꾸기 등등)
        
        infoGrade.text = item.grade.ToString();
        
        string statStr = "";
        if (item.attack > 0) statStr += $"공격력 +{item.attack}\n";
        if (item.hp > 0) statStr += $"체력 +{item.hp}\n";
        if (item.attackSpeed > 0) statStr += $"공격속도 +{item.attackSpeed}%\n";
        if (item.moveSpeed > 0) statStr += $"이동속도 +{item.moveSpeed}%\n";
        if (item.cooldownReduction > 0) statStr += $"쿨타임감소 +{item.cooldownReduction}%\n";
        
        infoStat.text = statStr;
        
        // 3. 특성 1번 채우기
        if (item.traits != null && item.traits.Length > 0) 
        {
            string t1 = item.traits[0];
            infoTrait1_Name.text = t1;
            // 사전에 있으면 설명 넣고, 없으면 빈칸
            infoTrait1_Desc.text = traitDescDict.ContainsKey(t1) ? traitDescDict[t1] : "";
        }
        else
        {
            infoTrait1_Name.text = "";
            infoTrait1_Desc.text = "";
        }

        // 4. 특성 2번 채우기
        if (item.traits != null && item.traits.Length > 0) 
        {
            string t2 = item.traits[1];
            infoTrait2_Name.text = t2;
            infoTrait2_Desc.text = traitDescDict.ContainsKey(t2) ? traitDescDict[t2] : "";
        }
        else
        {
            infoTrait2_Name.text = "";
            infoTrait2_Desc.text = "";
        }
        
        if (selectedItemName != null)
        {
            selectedItemName.text = item.name;
        }
    }

    public void HideItemInfo()
    {
        // infoPanel.SetActive(false); // 끄거나 내용을 비우거나
        infoName.text = "";
        infoDesc.text = "";
    }
}