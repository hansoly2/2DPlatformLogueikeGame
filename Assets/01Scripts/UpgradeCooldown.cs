using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeCooldown : MonoBehaviour
{
    [SerializeField] private int cost = 500;
    [SerializeField] private float cooldownReduction = 5f;
    [SerializeField] private float attackSpeed = 5f;

    public InteractType GetInteractType() => InteractType.Upgrade; // ✨ 추가

    public void Interact(Player player)
    {
        if (player.ResourseManager.Money >= cost)
        {
            player.ResourseManager.ChangeMoney(-cost);
            player.PlayerCooldownReductionChange(cooldownReduction); // Player에 메서드 만들면 연결!
            player.PlayerAttackSpeedChange(attackSpeed);
            Debug.Log("쿨타임 감소 완료!");
        }
    }
}
