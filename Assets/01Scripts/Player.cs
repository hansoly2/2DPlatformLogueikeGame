using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour, IDamaged
{
    // [싱글톤 & 매니저]
    public static Player Instance;
    public ResourseManager ResourseManager { get; private set; }
    
    // [이벤트]
    public delegate void Change(float value);
    public static event Change OnChangeHP;
    public static event Change OnChangeDamage; 

    // [1. 기본 스탯 (Base)]
    [Header("Base Stats")]
    [SerializeField] private float baseMaxHP = 100f;
    [SerializeField] private float baseDamage = 10f;
    [SerializeField] private float baseAttackSpeed = 1f;
    [SerializeField] private float baseMoveSpeed = 5f;
    [SerializeField] private float baseCoolReduction = 0f;

    // [2. 아이템 추가 스탯 (Added)]
    private float addedMaxHP = 0f;
    private float addedDamage = 0f;
    
    // [3. 아이템 비율 스탯 (Multiplier)]
    private float multDamage = 0f;
    private float multAttackSpeed = 0f;
    private float multMoveSpeed = 0f;
    private float multCoolReduction = 0f;

    // [실제 상태 변수]
    private float curHP;
    private float protective = 0f; // 보호막 수치

    // [특수 상태 플래그]
    public bool shield = false; // 1회 방어권
    public bool undying = false; // 부활 가능 여부
    public bool harfHitDamage = false; // 체력 절반일 때 뎀감
    public bool Curios4Level = false; // 골동품 4렙 효과
    public bool shieldPlusDamage;
    public bool isBurning = false;

    // [무적 관련]
    private bool isInvincible = false;
    private SpriteRenderer sr;
    [SerializeField] private float invincibilityDuration = 0.5f;
    [SerializeField] private float blinkSpeed = 0.1f;

    // [최종 스탯 프로퍼티 (자동 계산)]
    public float MaxHP => baseMaxHP + addedMaxHP;
    public float Damage 
    {
        get 
        {
            float totalMult = multDamage;

            // 가보(Heirloom) 효과 적용
            if (shieldPlusDamage && shield)
            {
                totalMult += 0.45f;
            }

            return (baseDamage + addedDamage) * (1f + totalMult);
        }
    }
    public float AttackSpeed => baseAttackSpeed * (1f + multAttackSpeed);
    public float MoveSpeed => baseMoveSpeed * (1f + multMoveSpeed);
    public float CooldownReduction => Mathf.Clamp(baseCoolReduction + multCoolReduction, 0f, 0.4f);
    
    public float CurHP => curHP;
    public float Protective => protective;

    private void Awake()
    {
        // 싱글톤 초기화
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            //Destroy(gameObject);
            return;
        }

        sr = GetComponentInChildren<SpriteRenderer>();
        ResourseManager = FindObjectOfType<ResourseManager>();
        
        InitScoreSet();
    }

    // 게임 시작 시 호출
    public void InitScoreSet()
    {
        curHP = MaxHP;
        OnChangeHP?.Invoke(curHP);
        Debug.Log($"[Player] 초기화 완료. MaxHP: {MaxHP}, CurHP: {curHP}");
    }

    // [데미지 처리 함수]
    public void TakeDamage(float damageAmount)
    {
        // 1. 무적이나 사망 상태면 무시
        if (curHP <= 0 || isInvincible) 
        {
            return;
        }

        // 2. 쉴드(1회 방어) 체크
        if (shield) 
        {
            shield = false; // 쉴드 소모
            return; 
        }

        float remainingDamage = damageAmount;

        // 3. 보호막(수치) 체크
        if (protective > 0)
        {
            if (protective >= remainingDamage)
            {
                protective -= remainingDamage;
                remainingDamage = 0;
            }
            else
            {
                remainingDamage -= protective;
                protective = 0;
            }
        }

        // 데미지가 다 막혔으면 종료
        if (remainingDamage <= 0) return;

        // 4. 특수 뎀감 아이템 체크
        if (harfHitDamage && curHP <= (MaxHP / 2))
        {
            remainingDamage *= 0.7f; // 30% 감소
        }

        // 5. 체력 감소
        float prevHP = curHP;
        curHP -= remainingDamage;
        OnChangeHP?.Invoke(curHP); // UI 갱신
        
        // 6. 생사 확인
        if (curHP > 0)
        {
            StartCoroutine(OnHitRoutine()); // 무적 시간
        }
        else
        {
            Die(); // 사망
        }
    }
    
    public void SetBurn(float duration, float damagePerSec)
    {
        if (!isBurning) StartCoroutine(BurnRoutine(duration, damagePerSec));
    }

    IEnumerator BurnRoutine(float duration, float damagePerSec)
    {
        isBurning = true;
        float elapsed = 0;

        while (elapsed < duration)
        {
            TakeDamage(damagePerSec); // 1초마다 데미지!
            elapsed += 1f;
            yield return new WaitForSeconds(1f);
        }

        isBurning = false;
    }

    private void Die()
    {
        Debug.Log("💀 [Player] 플레이어 사망!");
        
        // 조작 불가 상태로 변경
        GetComponent<PlayerControllerManager>().ChangeState(PlayerState.Dead);
    }

    // [아이템 효과 적용 함수들]
    public void ApplyItemStat(float hp, float atk, float atkP, float atkSpd, float moveSpd, float coolRed)
    {
        if (hp > 0)
        {
            // 1. 현재 비율 계산 (0.5)
            float hpRatio = curHP / MaxHP; 

            // 2. 최대 체력 증가
            addedMaxHP += hp; 

            // 3. 비율에 맞춰 현재 체력 재설정
            // (새로운 MaxHP * 0.5)
            curHP = MaxHP * hpRatio;
            
            OnChangeHP?.Invoke(curHP);
        }
        addedDamage += atk;
        multDamage +=  atkP / 100f;
        multAttackSpeed += atkSpd / 100f;
        multMoveSpeed += moveSpd / 100f;
        multCoolReduction += coolRed / 100f;

        Debug.Log($"[Player] 아이템 스탯 적용됨. \n" +
                  $"깡공+{atk}, 공증+{atkP/100}%, 체력+{hp}, 공속+{atkSpd/100}%, 이속+{moveSpd/100}%, 쿨감+{coolRed/100}%");
        Debug.Log($"[Player] 현재 최종 공격력: {Damage}");
    }

    public void RemoveItemStat(float hp, float atk, float atkP, float atkSpd, float moveSpd, float coolRed)
    {
        addedMaxHP -= hp;
        addedDamage -= atk;
        multDamage -= atkP;
        multAttackSpeed -= atkSpd;
        multMoveSpeed -= moveSpd;
        multCoolReduction -= coolRed;

        Debug.Log($"[Player] 아이템 스탯 제거됨.");
    }

    // 특정 스탯 변경용 함수들 (ItemEffect 호환용)
    public void PlayerDamageChange(float value)
    {
        multDamage += value;
        Debug.Log($"[Player] 공격력 증폭 변경: {value*100}% 추가됨. (현재 총 증폭: {multDamage*100}%)");
    }
    
    public void PlayerAttackSpeedChange(float value)
    {
        multAttackSpeed += value;
        Debug.Log($"[Player] 공속 변경: {value*100}%");
    }
    
    public void PlayerCooldownReductionChange(float value)
    {
        multCoolReduction += value;
        Debug.Log($"[Player] 쿨감 변경: {value*100}%");
    }
    
    public void PlayerMoveSpeedChange(float value)
    {
        multMoveSpeed += value;
        Debug.Log($"[Player] 이속 변경: {value*100}%");
    }

    public void PlayerMaxHPChange(float value)
    {
        addedMaxHP += value;
        OnChangeHP?.Invoke(curHP);
        Debug.Log($"[Player] 최대 체력 변경: {value}");
    }

    public void PlayerCurHPChange(float value)
    {
        float prev = curHP;
        curHP += value;
        if (curHP > MaxHP) curHP = MaxHP; // 최대 체력 넘지 않게
        OnChangeHP?.Invoke(curHP);
        Debug.Log($"[Player] 현재 체력 변경 (회복/감소): {prev} -> {curHP}");
    }

    // 보호막 적용
    public void ApplyProtective(float value, float time)
    {
        protective += value;
        Debug.Log($"[Player] 보호막 획득! 양: {value}, 시간: {time}초");
        StartCoroutine(ProtectiveTimer(time));
    }

    private IEnumerator ProtectiveTimer(float time)
    {
        yield return new WaitForSeconds(time);
        if (protective > 0)
        {
            Debug.Log("[Player] 보호막 시간 종료로 소멸.");
            protective = 0f; 
        }
    }

    // 무적 코루틴
    IEnumerator OnHitRoutine()
    {
        Debug.Log("[Player] 무적 상태 시작!");
        isInvincible = true;
        sr.color = new Color(1f, 0.5f, 0.5f, 1f); 
        yield return new WaitForSeconds(0.1f);

        float timer = 0f;
        while (timer < invincibilityDuration - 0.1f)
        {
            sr.color = new Color(1f, 1f, 1f, 0.4f);
            yield return new WaitForSeconds(blinkSpeed);
            sr.color = Color.white;
            yield return new WaitForSeconds(blinkSpeed);
            timer += blinkSpeed * 2;
        }

        sr.color = Color.white;
        isInvincible = false;
        Debug.Log("[Player] 무적 상태 종료.");
    }

    public void SetInvincible(bool value)
    {
        isInvincible = value;
    }

    // 골동품 효과
    public void SetCurios(bool value)
    {
        Curios4Level = value;
        if(value) StartCoroutine(CuriosRoutine());
        else StopCoroutine(CuriosRoutine());
        Debug.Log($"[Player] 골동품(Curios) 효과: {value}");
    }

    private IEnumerator CuriosRoutine()
    {
        while (Curios4Level)
        {
            if (curHP <= (MaxHP * 0.3f))
            {
                PlayerCurHPChange(1f);
            }
            yield return new WaitForSeconds(1f);
        }
    }
}