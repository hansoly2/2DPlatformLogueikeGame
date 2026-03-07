using System.Collections;
using UnityEngine;

public class Goblin : Enemy
{
    
    private void Update()
    {
        // 죽었으면 아무것도 안 함
        if (enemyState == STATE.Dead || enemyState == STATE.effected || enemyState == STATE.Attack) return;

        // 1. 플레이어 감지 못하면 순찰
        if (!isPlayerDetected)
        {
            enemyState = STATE.Search;
            MoveVelocity(nextMove);
            return;
        }
        
        // 2. 🐺 묘화가 원하는 "제자리 방패병" 전용 로직
        if (type == EnemyType.Shield)
        {
            return; // 여기서 로직 종료! (순찰도, 추격도 안 해!)
        }

        if (isPlayerDetected)
        {
            float dist = Vector2.Distance(Pos.position, playerPos);

            // --- 공격 가능한 상태 ---
            if (!isAttackCool && enemyState == STATE.Chase && dist <= attackRangeDist)
            {
                StartCoroutine(AttackRoutine());
            }
            // --- 쿨타임 중인 상태 ---
            else
            {
                if (type == EnemyType.Ranged) // 원거리
                {
                    if (dist < (attackRangeDist * 0.5f)) // 가까우면
                    {
                        enemyState = STATE.RunAway;
                        float runDir = (transform.position.x > playerPos.x) ? 1 : -1;
                        MoveVelocity(runDir); // 도망
                    }
                    else if (dist > (attackRangeDist)) // 멀면
                    {
                        enemyState = STATE.Chase;
                        float chaseDir = (playerPos.x > transform.position.x) ? 1 : -1;
                        MoveVelocity(chaseDir); // 추격
                    }
                    else // 안 가까우면
                    {
                        if (enemyState == STATE.RunAway) enemyState = STATE.Chase;
                        MoveVelocity(0); // 대기
                    }
                }
                else if (type == EnemyType.Melee) // 근거리
                {
                    if (dist > (attackRangeDist * 0.5f)) // 멀면
                    {
                        enemyState = STATE.Chase;
                        float chaseDir = (playerPos.x > transform.position.x) ? 1 : -1;
                        MoveVelocity(chaseDir); // 추격
                    }
                    else // 가까우면
                    {
                        MoveVelocity(0); // 대기
                    }
                }
            }
        }

        CheckCliff();
    }
    
    IEnumerator AttackRoutine()
    {
        enemyState = STATE.Attack; // 공격 시작!
        isAttackCool = true; // 1. 쿨타임 시작! (문 잠그기)
        MoveVelocity(0); // 제자리 고정

        // 공격 직전에 플레이어 쪽 바라보기
        float dirX = (playerPos.x > transform.position.x) ? 1 : -1;
        transform.localScale = new Vector3(dirX, 1, 1);

        Debug.Log("적 공격 시작!");
        // animator.SetTrigger("Attack"); // 애니메이션 있으면 켜기

        if (type == EnemyType.Ranged)
        {
            // --- 원거리 공격 ---
            yield return new WaitForSeconds(0.3f); 
            Vector2 straightDir = (playerPos.x > transform.position.x) ? Vector2.right : Vector2.left;
            
            ProjectileManager.Instance.Fire(bulletType, transform.position, straightDir, 5f, enemyDamage, gameObject.tag);
        }
        
        else if (type == EnemyType.Melee)
        {
            // 0.4초 딜레이 (칼 휘두르는 모션 시간)
            yield return new WaitForSeconds(0.4f);

            // 실제 타격 판정 (박스 안에 플레이어 있나?)
            Vector2 boxCenter = (Vector2)Pos.position + (Vector2.right * dirX * (BoxSize.x * 0.5f));
            Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(boxCenter, BoxSize, 0);
            foreach (Collider2D collider in collider2Ds)
            {
                if (collider.CompareTag("Player"))
                {
                    Debug.Log("Player공격");
                    // 플레이어의 IDamaged 인터페이스를 찾아서 데미지 줌
                    IDamaged damaged = collider.GetComponent<IDamaged>();
                    damaged?.TakeDamage(enemyDamage);
                }
            }
        }
        
        // 공격 후딜 (모션 끝날 때까지 대기)
        yield return new WaitForSeconds(2.0f); // 1초 후딜
        
        // 후딜 끝나면 바로 움직일 수 있게!
        enemyState = STATE.Chase;

        // 쿨타임은 백그라운드에서 따로 돌림
        StartCoroutine(CooldownTimer(attackCooldown));
        
        isAttackCool = false; // 3. 쿨타임 해제! (이제 다시 공격 가능)
    }
    
    public override void TakeDamage(float damage)
    {
        // 1. 방패병일 때만 작동하는 가드 로직
        if (type == EnemyType.Shield)
        {
            // 플레이어의 위치(playerPos)와 내 위치를 비교
            float dirToPlayer = playerPos.x - transform.position.x;
            float lookDir = transform.localScale.x;

            // 🐺 핵심: 플레이어가 내 앞에 있고(방향 일치), 내가 그쪽을 보고 있다면!
            // (오른쪽 보고 있는데 플레이어도 오른쪽에 있거나, 왼쪽 보고 있는데 플레이어도 왼쪽에 있을 때)
            if ((dirToPlayer > 0 && lookDir > 0) || (dirToPlayer < 0 && lookDir < 0))
            {
                Debug.Log("🛡️ 팅! 방패에 막혔습니다!");
                return; // 데미지 계산을 아예 안 하고 여기서 끝내버려! (무적)
            }
        }

        // 2. 방패병이 아니거나, 뒤에서 맞았으면? 부모의 원래 기능을 실행해!
        base.TakeDamage(damage); 
    }
}
