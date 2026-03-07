using UnityEngine;
using System;

/// 인벤토리 시스템의 전체 로직을 관리하는 매니저 클래스.
/// 싱글톤으로 구현되어 게임 내 어디서든 쉽게 접근 가능.
public class InventoryManager : MonoBehaviour
{
    #region Singleton
    // 싱글톤 패턴: 이 게임에 InventoryManager는 단 하나만 존재하도록 보장.
    public static InventoryManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // 씬이 전환되어도 이 매니저 오브젝트가 파괴되지 않도록 설정.
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            // 이미 인스턴스가 존재하면, 새로 생긴 이 오브젝트는 파괴.
            Destroy(gameObject);
            return;
        }

        // 게임이 시작될 때 플레이어의 인벤토리 데이터 객체를 생성.
        PlayerInventory = new Inventory(9);
    }
    #endregion

    /// 플레이어의 인벤토리 데이터.
    /// InventoryManager는 이 데이터를 '소유'하고 '관리'함.
    public Inventory PlayerInventory { get; private set; }

    /// 인벤토리의 내용이 변경될 때마다 발생할 이벤트.
    /// UI 같은 다른 시스템들이 이 이벤트를 '구독'하여 변경사항을 감지.
    public event Action OnInventoryChanged;


    /// 외부(예: DroppedItem)에서 아이템 추가를 요청할 때 호출되는 메서드.
    /// 아이템 추가와 관련된 모든 '게임 로직'을 처리.
    /// <param name="item">획득한 아이템 데이터</param>
    public void AddItem(Item item)
    {
        // 1. 데이터 계층에 아이템 추가 시도.
        bool added = PlayerInventory.Add(item);

        // 2. 추가에 성공했다면, 관련된 로직들을 실행.
        if (added)
        {
            Debug.Log($"[InventoryManager] {item.name} 추가됨.");

            // 3. 아이템 효과 적용 시스템에 효과 적용을 '명령'.
            // ItemEffect가 존재하는지 확인하여 안정성 확보.
            if (ItemEffect.Instance != null)
            {
                ItemEffect.Instance.ApplyEffect(item);
            }
            
            // 4. 인벤토리가 변경되었다고 외부에 '방송' (이벤트 호출).
            // UI 등이 이 신호를 듣고 스스로 업데이트함.
            OnInventoryChanged?.Invoke();
        }
    }

    /// <summary>
    /// 외부에서 아이템 제거를 요청할 때 호출되는 메서드.
    /// </summary>
    /// <param name="item">제거할 아이템 데이터</param>
    public void RemoveItem(Item item)
    {
        // 1. 데이터 계층에 아이템 제거 시도.
        bool removed = PlayerInventory.Remove(item);

        // 2. 제거에 성공했다면, 관련된 로직들을 실행.
        if (removed)
        {
            Debug.Log($"[InventoryManager] {item.name} 제거됨.");

            // 3. 아이템 효과 제거를 '명령'.
            if (ItemEffect.Instance != null)
            {
                ItemEffect.Instance.RemoveItemTrait(item);
            }
            
            // 4. 인벤토리가 변경되었다고 '방송'.
            OnInventoryChanged?.Invoke();
        }
    }
}