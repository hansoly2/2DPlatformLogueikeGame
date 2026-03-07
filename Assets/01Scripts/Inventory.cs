// --- Inventory.cs ---
using System.Collections.Generic;
using System; // [Serializable] 속성을 사용하기 위해 필요

/// 아이템 데이터를 순수하게 저장하고 관리하는 클래스.
/// MonoBehaviour를 상속받지 않으므로, 유니티 씬 오브젝트에 붙일 수 없음.
/// 데이터 저장/불러오기를 용이하게 하기 위해 설계됨.
[Serializable] // 이 클래스를 직렬화(저장 가능한 형태로 변환)할 수 있도록 설정
public class Inventory
{
    // C#의 속성(Property)을 사용하여 외부에서는 읽기만 가능하도록 설정.
    // 이렇게 하면 외부에서 실수로 리스트 자체를 바꾸는 것을 방지할 수 있음 (안정성 증가).
    public List<Item> Items { get; private set; }
    public int Capacity { get; private set; }

    /// Inventory 클래스의 생성자.
    /// 인벤토리가 처음 만들어질 때 호출됨.
    /// <param name="capacity">인벤토리의 최대 용량</param>
    public Inventory(int capacity)
    {
        this.Capacity = capacity;
        Items = new List<Item>(capacity); // 용량만큼 미리 공간을 할당하여 성능 최적화
    }

    /// <summary>
    /// 인벤토리에 새 아이템을 추가합니다.
    /// </summary>
    /// <param name="item">추가할 아이템</param>
    /// <returns>추가 성공 시 true, 공간이 없어 실패 시 false</returns>
    public bool Add(Item item)
    {
        // 인벤토리가 꽉 찼는지 확인
        if (Items.Count >= Capacity)
        {
            UnityEngine.Debug.LogWarning("인벤토리가 가득 찼습니다!");
            return false;
        }

        Items.Add(item);
        return true;
    }

    
    /// 인벤토리에서 특정 아이템을 제거합니다.
    /// <param name="item">제거할 아이템</param>
    /// <returns>제거 성공 시 true, 해당 아이템이 없어 실패 시 false</returns>
    public bool Remove(Item item)
    {
        // List.Remove()는 해당 아이템이 리스트에 있으면 제거하고 true를 반환.
        return Items.Remove(item);
    }
}