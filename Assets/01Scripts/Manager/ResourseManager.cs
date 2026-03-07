using UnityEngine;
using System;

public class ResourseManager : MonoBehaviour
{
    public static ResourseManager Inst { get; private set; }

    PlayerData data;

    public static event Action<int> OnChangeGem;
    public static event Action<int> OnChangeMoney;

    private int gem;
    private int money;  

    public int Gem => gem;

    public int Money => money;

    private void Awake()
    {
        if (Inst == null)
        {
            Inst = this;
            DontDestroyOnLoad(gameObject);
            LoadGameData(); 
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    
    private void LoadGameData()
    {
        data = DataManager.Load(); // this.data에 저장
        if (data != null)
        {
            gem = data.gem;
            money = data.money;
            Debug.Log($"[DataManager] 데이터 로드 완료. Gem: {gem}, Money: {money}");
        }
        else
        {
            data = new PlayerData(); // 로드 실패 시 빈 데이터 생성
            Debug.LogError("[DataManager] 데이터 로드 실패! 새 데이터 생성.");
        }
    }
    
    private void Start()
    {
        // UIManager가 준비될 시간을 주고, 한 번 더 갱신!
        OnChangeGem?.Invoke(gem);
        OnChangeMoney?.Invoke(money);
    }
    
    private void SaveGameData()
    {
        PlayerData data = new PlayerData();
        data.gem = this.gem;
        data.money = this.money;

        DataManager.Save(data);
        Debug.Log($"[DataManager] 데이터 저장 완료. Gem: {gem}, Money: {money}");
    }

    // [중요] 게임 끌 때 자동 저장
    private void OnApplicationQuit()
    {
        SaveGameData();
    }
    
    public void ChangeMoney(int value)
    {
        money += value;
        OnChangeMoney?.Invoke(money);
    }

    public void ChangeGem(int value)
    {
        gem += value;
        OnChangeGem?.Invoke(gem);
    }
}
