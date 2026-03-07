using System.Collections;
using UnityEngine;

public enum EnemyType
{
    Melee,  // 근접 (칼질)
    Ranged,  // 원거리 (활)
    Shield,
    Boss
}

public class Enemy : MonoBehaviour, IDamaged
{
    // [공부 포인트 1] 상태(State)를 명확하게 나눕니다.
    // 기존에는 Attack 상태에서 이동도 했지만, 이제는 Chase(추격)와 Attack(공격)을 분리합니다.
    public enum STATE
    {
        Search, // 정찰: 플레이어를 못 찾았을 때 왔다갔다함
        Chase,  // 추격: 플레이어를 발견하고 쫓아가는 중 (공격 사거리 밖)
        RunAway,
        Attack, // 공격: 사거리 안에 들어와서 때리는 중 (이동 멈춤)
        effected,
        Dead    // 사망
    }   

    public delegate void MonsterEvent();
    public static event MonsterEvent OnMonsterDied;
    public static event MonsterEvent OnMonsterHit;

    [Header("상태 확인용")]
    public STATE enemyState; // 현재 상태

    [Header("스탯 설정")]
    public float enemyHP = 50f;
    public float enemyDamage = 10f;
    public float speed = 2f;

    [Header("AI 설정")]
    public float attackRangeDist = 1.5f; // 이 거리 안으로 들어오면 공격 시작
    public float attackCooldown = 2.0f;  // 한 번 때리고 쉴 시간 (멍때리기)
    public bool isAttackCool = false;   // 지금 쿨타임 중인지 체크하는 스위치
    
    [Header("적 종류 설정")]
    public EnemyType type; // 에디터에서 설정 (Melee or R anged)
    public ProjectileType bulletType; // 원거리일 때만 씀

    // 컴포넌트들
    protected Rigidbody2D rig;
    protected SpriteRenderer sr;
    
    // 공격 판정 관련
    public Transform Pos; // 공격 박스 중심점
    public Vector2 BoxSize; // 공격 박스 크기

    // 플레이어 정보
    protected Vector3 playerPos; // 플레이어의 실시간 위치
    protected bool isPlayerDetected = false; // "플레이어를 발견했는가?"

    // 정찰(Search) 때 쓸 변수
    protected int nextMove; // -1:왼쪽, 0:정지, 1:오른쪽

    // (상태이상 변수들은 그대로 둠)
    public bool isPoisoned = false;
    public bool isFreezed = false;
    public bool isBleeding = false;
    public bool BloodXDamage = false;
    public bool FreezedXDamage = false;
    public bool HasPoison() => isPoisoned;
    public bool HasFreeze() => isFreezed;
    public bool HasBlood() => isBleeding;

    protected virtual void Awake()
    {
        rig = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        enemyState = STATE.Search;
        
        // 정찰 AI (혼자 생각하기) 시작
        if(type != EnemyType.Boss) StartCoroutine(ThinkRoutine());
        BoxSize = new Vector2(attackRangeDist, 1.85f);
    }

    // [공부 포인트 4] Rigidbody를 이용한 물리 이동 함수
    // transform.position을 직접 바꾸면 벽을 뚫거나 넉백이 안 먹힐 수 있어서 이걸 씁니다.
    protected void MoveVelocity(float dir)
    {
        // 1. 방향 전환
        if (dir != 0)
        {
            transform.localScale = new Vector3(dir > 0 ? 1 : -1, 1, 1);
        }

        // 2. [추가] 벽 체크 (Raycast)
        // 내 위치에서 이동하려는 방향으로 0.6f만큼 레이저 쏘기
        // (LayerMask는 "Ground"나 "Wall" 레이어만 감지하게 설정)
        Vector2 direction = dir > 0 ? Vector2.right : Vector2.left;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, 0.6f, LayerMask.GetMask("Ground"));

        // 벽이 감지되면 이동 중지!
        if (hit.collider != null) 
        {
            return; 
        }

        // 3. 이동
        transform.position += new Vector3(dir * speed * Time.deltaTime, 0, 0);
    }

    // 플레이어 감지 (자식 오브젝트인 EnemyRecognize가 호출해줌)
    public void OnPlayerRecognized(Transform player)
    {
        isPlayerDetected = true;
        playerPos = player.position;
    }

    public void OnPlayerLost()
    {
        isPlayerDetected = false;
    }

    // 정찰 AI (혼자 돌아다니기)
    IEnumerator ThinkRoutine()
    {
        while (true)
        {
            // 정찰 상태일 때만 랜덤으로 방향 바꿈
            if (enemyState == STATE.Search)
            {
                nextMove = Random.Range(-1, 2); // -1(왼), 0(멈춤), 1(오) 중 하나
                
                // 1~3초 동안은 그 방향 유지
                yield return new WaitForSeconds(Random.Range(1f, 3f));
            }
            else
            {
                // 추격 중일 때는 생각할 필요 없으니 자주 체크
                yield return new WaitForSeconds(0.5f);
            }
        }
    }
    


    // 맞았을 때 (IDamaged 인터페이스 구현)
    public virtual void TakeDamage(float damage)
    {
        // 상태이상 데미지 계산 (기존 로직)
        float finalDamage = damage;
        if (FreezedXDamage) finalDamage *= 2;
        if (BloodXDamage) finalDamage *= 1.4f;

        enemyHP -= finalDamage;
        OnMonsterHit?.Invoke();
        
        Debug.Log($"적 맞음! 남은 체력: {enemyHP}");

        if (enemyHP <= 0)
        {
            OnDied();
        }
        else 
        {
            // 피격 시 넉백 코루틴 실행
            StartCoroutine(KnockbackRoutine());
        }
    }
    
    IEnumerator KnockbackRoutine()
    {
        // 1. 상태 변경: 피격 상태(effected)로 전환하여 이동 및 공격 로직 중지
        enemyState = STATE.effected;

        // 2. 넉백 방향 계산: (자신의 위치 - 플레이어 위치)를 정규화하여 밀려날 방향 설정
        // 추격 로직에서 갱신된 playerPos 활용
        Vector2 knockbackDir = (transform.position - playerPos).normalized; 
        
        // 3. 물리력 적용: Impulse 모드로 순간적인 힘을 가함
        // x축: 밀려나는 힘, y축: 살짝 띄우는 힘
        rig.velocity = Vector2.zero; // 기존 속도 초기화 (미끄러짐 방지)
        rig.AddForce(new Vector2(knockbackDir.x * 3f, 2f), ForceMode2D.Impulse);

        // 4. 넉백 지속 시간 (경직 시간)
        yield return new WaitForSeconds(0.3f);

        // 5. 상태 복구
        rig.velocity = Vector2.zero; // 물리력 초기화
        
        // 빙결 상태가 아닐 경우에만 행동 상태로 복귀
        if (!isFreezed) 
        {
            // 피격 후 즉시 공격보다는 추격 상태로 전환하여 재정비하도록 설정
            enemyState = STATE.Chase; 
        }
    }
    
    // 낭떠러지 체크 (앞에 땅 없으면 멈춤)
    protected void CheckCliff()
    {
        if (enemyState == STATE.Chase) return; 
        // 움직이고 있을 때만 체크
        if (rig.velocity.x == 0) return;

        // 내 앞쪽 발밑 위치 계산
        Vector2 frontVec = new Vector2(transform.position.x + (transform.localScale.x * 0.5f), transform.position.y);
        
        // 아래로 레이저 쏴보기
        RaycastHit2D raycast = Physics2D.Raycast(frontVec, Vector3.down, 1f, LayerMask.GetMask("Ground"));

        // 땅이 없으면?
        if (raycast.collider == null)
        {
            // 멈춰!
            rig.velocity = new Vector2(0, rig.velocity.y);

            // 만약 정찰 중이었다면 반대쪽으로 가라고 방향을 바꿔줌
            if (enemyState == STATE.Search)
            {
                nextMove *= -1;
            }
        }
    }
    
    protected IEnumerator CooldownTimer(float time)
    {
        yield return new WaitForSeconds(time);
        isAttackCool = false;
    }

    protected virtual void OnDied()
    {
        if (enemyState == STATE.Dead) return;
        enemyState = STATE.Dead; // 죽음 상태로 변경

        OnMonsterDied?.Invoke();
        
        // animator.SetTrigger("Die");
        Destroy(gameObject, 0.5f); // 0.5초 뒤에 오브젝트 삭제
    }

    // (상태이상 코루틴은 아래에 그대로 두면 됩니다)

    public void SetPoison(bool value, float time, float damage, float Interval)
    {
        // 이미 독 걸려있으면 코루틴 중복 실행 방지 로직이 필요할 수 있지만, 일단은 실행
        if(!isPoisoned) StartCoroutine(Poisoned(value, time, damage, Interval));
    }

    public IEnumerator Poisoned(bool value, float time, float damage, float interval)
    {
        isPoisoned = value;
        float elapsed = 0;
        
        while (elapsed < time)
        {
            // 데미지 입히기
            TakeDamage(damage);
            
            // 시간 더하기 (기다린 시간만큼 더해야 함!)
            elapsed += interval; 
            
            // 대기
            yield return new WaitForSeconds(interval);
        }
        
        isPoisoned = false;
    }

    public void SetFreeze(bool value, float time, bool damage)
    {
        if(!isFreezed) StartCoroutine(Freezed(value, time, damage));
    }

    public IEnumerator Freezed(bool value, float time, bool damage)
    {
        isFreezed = value;
        FreezedXDamage = damage;
        
        // [중요] 얼었으니까 미끄러지지 않게 강제로 멈춤!
        rig.velocity = Vector2.zero; 
        
        // 현재 상태를 저장해두고 effected로 변경 (Update 로직 정지)
        STATE preState = enemyState;
        enemyState = STATE.effected;

        yield return new WaitForSeconds(time); // 그냥 시간만큼 대기하면 됨 (while문 필요 없음)

        isFreezed = false;
        FreezedXDamage = false;
        
        // 얼음 풀리면 다시 원래 상태(Search 등)로 복귀하거나, Chase로 초기화
        enemyState = STATE.Chase; 
    }

    public void SetBleeding(bool value, float time, float damage, bool X2damage)
    {
        if(!isBleeding) StartCoroutine(bleeding(value, time, damage, X2damage));
    }

    public IEnumerator bleeding(bool value, float time, float damage, bool X2damage)
    {
        isBleeding = value;
        BloodXDamage = X2damage;
        float elapsed = 0;
        
        while (elapsed < time)
        {
            TakeDamage(damage);
            
            // 1초 간격이라고 가정
            elapsed += 1f; 
            yield return new WaitForSeconds(1f);
        }
        
        isBleeding = false;
        BloodXDamage = false;
    }
    
    // 에디터에서 공격 범위 그리기
    protected void OnDrawGizmos()
    {
        BoxSize = new Vector2(attackRangeDist, 1.85f);
        Vector2 boxCenter = (Vector2)Pos.position + (Vector2.right * 1 * (BoxSize.x * 0.5f));
        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(boxCenter, BoxSize, 0);
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(boxCenter, BoxSize);
    }
}
