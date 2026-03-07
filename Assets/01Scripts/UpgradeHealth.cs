using System.Collections;
using System.Collections.Generic;
using System.Resources;
using UnityEngine;

public class UpgradeHealth : MonoBehaviour, INPCInteractable
{
    [SerializeField] private int cost = 300;
    [SerializeField] private float upgradeAmount = 15f;
    
    public InteractType GetInteractType() => InteractType.Upgrade;

    public void Interact(Player player)
    {
        // 전달받은 player 객체를 통해 ResourseManager의 Money에 접근합니다.
        if (player.ResourseManager.Money >= cost)
        {
            // 돈을 차감하고, 체력을 업그레이드합니다.
            player.ResourseManager.ChangeMoney(-cost);
            player.PlayerMaxHPChange(upgradeAmount);

            Debug.Log($"체력 업그레이드 완료! (현재 최대 체력: {player.MaxHP})");
        }
        else
        {
            Debug.Log("돈이 부족합니다!");
        }
    }
}
