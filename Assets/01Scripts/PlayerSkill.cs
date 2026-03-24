using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using static Player;
using static UnityEditor.PlayerSettings;

public class PlayerSkill : MonoBehaviour
{
    public delegate void Skill();
    public static event Skill OnSkill;

    private Vector3 moveDelta;
    private Animator anims;
    private Rigidbody2D rig;
    private BoxCollider2D boxCol;
    private GameObject obj;
    private Player player;
    private PlayerControllerManager playerControllerManager;
    public Transform Pos;
    
    private UIManager uiManager;

    // 쿨타임 시간
    private float skill1CoolTime = 24f;
    private float skill2CoolTime = 30f;
    
    // 쿨타임 중인지 확인하는 변수
    private bool isSkill1Cool = false;
    private bool isSkill2Cool = false;
    
    private float skillCastTime = 0.5f; 


    private void Awake()
    {
        TryGetComponent<Rigidbody2D>(out rig);
        anims = GetComponentInChildren<Animator>(); 
        if (anims == null)
        {
            Debug.LogError("묘화야, 자식 오브젝트에 애니메이터가 없는 것 같아! 확인해줘! ㅠㅠ");
        }
        player = GetComponent<Player>();
        playerControllerManager = GetComponent<PlayerControllerManager>();
        uiManager = FindObjectOfType<UIManager>();
    }

    private void Update()
    {
        // 입력 + 상태 체크 (Idle일 때만)
        if (playerControllerManager.currentState == PlayerState.Idle)
        {
            // 입력 + 상태 체크 (Idle일 때만)
            if (playerControllerManager.currentState == PlayerState.Idle)
            {
                if (Input.GetKeyDown(KeyCode.S))
                {
                    StartCoroutine(Skill1Routine());
                }

                if (Input.GetKeyDown(KeyCode.D))
                {
                    StartCoroutine(Skill2Routine());
                }
            }
        }
    }

    private IEnumerator Skill1Routine()
    {
        if (isSkill1Cool) yield break;

        isSkill1Cool = true;
        float realCoolTime = skill1CoolTime * (1f - player.CooldownReduction);
        StartCoroutine(CooldownTimer(1, realCoolTime));

        Debug.Log("Use Skill 1");

        // [수정] 0.1초 정도 딜레이를 줘서 애니메이션 타이밍 맞추기?
        // yield return new WaitForSeconds(0.1f); 
        anims.SetTrigger(AnimHash.Skill1);

        Vector2 BoxSize = new Vector2(4f, 2f);
        
        Debug.Log("Use Skill 1 - 다단히트 시작!");
        if (uiManager != null)
        {
            uiManager.StartCooldown(1, skill1CoolTime);
        }

        // [3번 반복]
        for (int i = 0; i < 7; i++)
        {
            // 1. 공격 판정
            Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(Pos.position, BoxSize, 0);
            foreach (Collider2D collider in collider2Ds)
            {
                if (collider.CompareTag("Enemy"))
                {
                    IDamaged damaged = collider.GetComponent<IDamaged>();
                    // 데미지 (다단히트니까 좀 약하게? 아니면 그대로?)
                    damaged?.TakeDamage(player.Damage * 0.5f); 
                }
            }

            // 2. 0.1초 대기 (타격 간격)
            yield return new WaitForSeconds(0.1f);
        }

        yield return new WaitForSeconds(skillCastTime); 
        playerControllerManager.SetIdle();
        Debug.Log("Skill 1 Motion End");
    }

    private IEnumerator Skill2Routine()
    {
        // 1. 쿨타임 체크
        if (isSkill2Cool) yield break;

        // 2. 쿨타임 시작 및 상태 변경
        isSkill2Cool = true;
        float realCoolTime = skill2CoolTime * (1f - player.CooldownReduction);
        StartCoroutine(CooldownTimer(2, realCoolTime));
        if (uiManager != null)
        {
            uiManager.StartCooldown(2, skill2CoolTime);
        }

        playerControllerManager.ChangeState(PlayerState.Skill);

        Debug.Log("Use Skill 2");
        anims.SetTrigger(AnimHash.Skill2Start);

        // 3. 공격 판정
        Vector2 BoxSize = new Vector2(10f, 3f);
        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(Pos.position, BoxSize, 0);
        foreach (Collider2D collider in collider2Ds)
        {
            if (collider.CompareTag("Enemy"))
            {
                IDamaged damaged = collider.GetComponent<IDamaged>();
                damaged.TakeDamage(player.Damage * 3f);
            }
        }

        // 4. 물리 효과 (돌진 등)
        float originalGravity = rig.gravityScale; // 원래 중력 저장 (3f 대신 현재 값 가져오기)
        rig.gravityScale = 0f;
        rig.velocity = new Vector2(transform.localScale.x * 30f, 0f);

        // 5. 돌진 시간만큼 대기 (이게 모션 시간 역할)
        yield return new WaitForSeconds(0.1f); // 0.1초 동안 돌진

        // 6. 물리 복구
        rig.velocity = Vector2.zero;
        rig.gravityScale = originalGravity;

        // 7. 상태 복구 (움직임 가능)
        playerControllerManager.SetIdle();
        Debug.Log("Skill 2 Motion End");
    }

    // 쿨타임만 따로 계산하는 코루틴 (백그라운드에서 돌아감)
    private IEnumerator CooldownTimer(int skillNum, float time)
    {
        yield return new WaitForSeconds(time);

        if (skillNum == 1)
        {
            isSkill1Cool = false;
            Debug.Log("Skill 1 Ready");
        }
        else if (skillNum == 2)
        {
            isSkill2Cool = false;
            Debug.Log("Skill 2 Ready");
        }
    }

    //private void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.blue;
    //    Gizmos.DrawWireCube(Pos.position, new Vector2(10f, 3f));
    //    Gizmos.DrawWireCube(Pos.position, new Vector2(4f, 2f));
    //}
}
