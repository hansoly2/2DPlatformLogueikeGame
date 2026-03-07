using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeAttackDamage : MonoBehaviour, INPCInteractable
{
    [SerializeField] private int cost = 1000;
    [SerializeField] private float damageIncrease = 10f;
    
    public InteractType GetInteractType() => InteractType.Upgrade;
    public void Interact(Player player)
    {
        Debug.Log("공격력 업그레이드 NPC 감지됨");

        // 전달받은 player 객체를 통해 ResourseManager의 Money에 접근합니다.
        if (player.ResourseManager.Money >= cost)
        {
            player.ResourseManager.ChangeMoney(-cost);
            player.PlayerDamageChange(damageIncrease);

            Debug.Log($"공격력 업그레이드 완료! (현재 데미지: {player.Damage})");
        }
        else
        {
            Debug.Log("돈이 부족합니다!");
        }
    }
}
