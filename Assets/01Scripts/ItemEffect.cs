using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ItemEffect : MonoBehaviour
{
    public static ItemEffect Instance { get; private set; }
    Player player;

    private void Awake()
    {
        // 2. InventoryManager의 Awake 로직과 통일
        if (Instance == null)
        {
            Instance = this;
            // DontDestroyOnLoad(gameObject); // 필요하다면 켜줘!
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        player = FindObjectOfType<Player>();

        // 🐺 [미오의 자동화 비책!] 
        // 스크립트가 없으면 알아서 붙여라! (내 몸에 직접 붙임)
        AddEffectsAutomatically();
    }

    public void ApplyEffect(Item item)
    {
        player.ApplyItemStat(item.hp, 0,item.attack, item.attackSpeed, item.moveSpeed, item.cooldownReduction);

        if (item.traits != null)
        {
            foreach (string trait in item.traits)
            {
                TriggerTraitEffect(trait);
            }
        }
    }

    public void RemoveItemTrait(Item item)
    {
        player.RemoveItemStat(item.hp, 0, item.attack, item.attackSpeed, item.moveSpeed, item.cooldownReduction);
        if (item.traits != null)
        {
            foreach (string trait in item.traits)
            {
                RemoveTraitEffect(trait);
            }
        }
    }

    private void TriggerTraitEffect(string traitName)
    {
        switch (traitName)
        {
            case "독살": GetComponent<EffectPoison>()?.UpLevel(); break;
            case "가보": GetComponent<EffectHeirloom>()?.UpLevel(); break;
            case "신속": GetComponent<EffectSwift>()?.UpLevel(); break;
            case "절대영도": GetComponent<EffectAbsolute>()?.UpLevel(); break;
            case "과다출혈": GetComponent<EffectBleeding>()?.UpLevel(); break;
            case "전리품": GetComponent<EffectLoot>()?.UpLevel(); break;
            case "요새": GetComponent<EffectFortress>()?.UpLevel(); break;
            case "용기": GetComponent<EffectCourage>()?.UpLevel(); break;
            case "골동품": GetComponent<EffectCurios>()?.UpLevel(); break;
            case "마나 순환": GetComponent<EffectManacycle>()?.UpLevel(); break;
            case "성물": GetComponent<EffectRelic>()?.UpLevel(); break;
            case "무구": GetComponent<EffectWeapon>()?.UpLevel(); break;
            case "보물": GetComponent<EffectTreasure>()?.UpLevel(); break;
            case "부두 인형": GetComponent<EffectVoodoo>()?.UpLevel(); break;
            case "찢겨진": GetComponent<EffectTorn>()?.UpLevel(); break;
            case "신": GetComponent<EffectGod>()?.UpLevel(); break;
        }
    }
    
    private void RemoveTraitEffect(string traitName)
    {
        switch (traitName)
        {
            case "독살": GetComponent<EffectPoison>()?.DownLevel(); break;
            case "가보": GetComponent<EffectHeirloom>()?.DownLevel(); break;
            case "신속": GetComponent<EffectSwift>()?.DownLevel(); break;
            case "절대영도": GetComponent<EffectAbsolute>()?.DownLevel(); break;
            case "과다출혈": GetComponent<EffectBleeding>()?.DownLevel(); break;
            case "전리품": GetComponent<EffectLoot>()?.DownLevel(); break;
            case "요새": GetComponent<EffectFortress>()?.DownLevel(); break;
            case "용기": GetComponent<EffectCourage>()?.DownLevel(); break;
            case "골동품": GetComponent<EffectCurios>()?.DownLevel(); break;
            case "마나 순환": GetComponent<EffectManacycle>()?.DownLevel(); break;
            case "성물": GetComponent<EffectRelic>()?.DownLevel(); break;
            case "무구": GetComponent<EffectWeapon>()?.DownLevel(); break;
            case "보물": GetComponent<EffectTreasure>()?.DownLevel(); break;
            case "부두 인형": GetComponent<EffectVoodoo>()?.DownLevel(); break;
            case "찢겨진": GetComponent<EffectTorn>()?.DownLevel(); break;
            case "신": GetComponent<EffectGod>()?.DownLevel(); break;
        }
    }
    
    private void AddEffectsAutomatically()
    {
        // 하나씩 체크해서 없으면 AddComponent 해주는 기능이야!
        if (!GetComponent<EffectPoison>()) gameObject.AddComponent<EffectPoison>();
        if (!GetComponent<EffectHeirloom>()) gameObject.AddComponent<EffectHeirloom>();
        if (!GetComponent<EffectSwift>()) gameObject.AddComponent<EffectSwift>();
        if (!GetComponent<EffectAbsolute>()) gameObject.AddComponent<EffectAbsolute>();
        if (!GetComponent<EffectBleeding>()) gameObject.AddComponent<EffectBleeding>();
        if (!GetComponent<EffectLoot>()) gameObject.AddComponent<EffectLoot>();
        if (!GetComponent<EffectFortress>()) gameObject.AddComponent<EffectFortress>();
        if (!GetComponent<EffectCourage>()) gameObject.AddComponent<EffectCourage>();
        if (!GetComponent<EffectCurios>()) gameObject.AddComponent<EffectCurios>();
        if (!GetComponent<EffectManacycle>()) gameObject.AddComponent<EffectManacycle>();
        if (!GetComponent<EffectRelic>()) gameObject.AddComponent<EffectRelic>();
        if (!GetComponent<EffectWeapon>()) gameObject.AddComponent<EffectWeapon>();
        if (!GetComponent<EffectTreasure>()) gameObject.AddComponent<EffectTreasure>();
        if (!GetComponent<EffectVoodoo>()) gameObject.AddComponent<EffectVoodoo>();
        if (!GetComponent<EffectTorn>()) gameObject.AddComponent<EffectTorn>();
        if (!GetComponent<EffectGod>()) gameObject.AddComponent<EffectGod>();
        
        Debug.Log("🐺 미오: 모든 특성 스크립트를 자동으로 장착 완료했어!");
    }
}
