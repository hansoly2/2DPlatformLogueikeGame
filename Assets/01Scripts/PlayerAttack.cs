using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public delegate void OnAttack();
    public static event OnAttack OnAttacking;
    
    
    private PlayerControllerManager playerControllerManager;
    private Player player;
    private Animator anims;
    
    public Transform attackRange;
    private Enemy enemy;
    public Transform Pos;
    private Vector2 BoxSize = new Vector2(2.45f, 1.85f);
    
    public float attackTime = 0.7f;
    
    private void Awake()
    {
        anims = GetComponentInChildren<Animator>(); 
        if (anims == null)
        {
            Debug.LogError("묘화야, 자식 오브젝트에 애니메이터가 없는 것 같아! 확인해줘! ㅠㅠ");
        }
        
        playerControllerManager = GetComponent<PlayerControllerManager>();
        player = GetComponent<Player>();
        if (playerControllerManager == null)
        {
            Debug.LogError("PlayerControllerManager를 찾을 수 없습니다!");
        }
        if (player == null)
        {
            Debug.LogError("player 찾을 수 없습니다!");
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C) && playerControllerManager.canAttack)
        {
            StartCoroutine(Attack()); // 이름만 바꿈
        }
    }

    IEnumerator Attack()
    {
        playerControllerManager.ChangeState(PlayerState.Attack);
        
        Debug.Log("Attacking");
        anims.SetTrigger(AnimHash.Attack); // 애니메이션 실행

        // [타격 판정]
        // (필요하다면 여기에 yield return new WaitForSeconds(0.1f); 등을 넣어 타격 타이밍 조절 가능)
        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(Pos.position, BoxSize, 0);
        foreach (Collider2D collider in collider2Ds)
        {
            if (collider.CompareTag("Enemy"))
            {
                OnAttacking?.Invoke();
                IDamaged damaged = collider.GetComponent<IDamaged>();
                damaged?.TakeDamage(player.Damage);
            }
        }

        // [대기] 공격 모션이 끝날 때까지 기다림
        float waitTime = attackTime / player.AttackSpeed; 
        yield return new WaitForSeconds(waitTime);

        // [끝] 상태 복구: "공격 끝났어. 다시 움직여도 돼."
        playerControllerManager.SetIdle();
        Debug.Log("Attack end");
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(Pos.position, BoxSize);
    }
}
