using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BossState
{
    Phase1,
    Phase2
}

[System.Serializable]
public struct BossPhaseData {
    public Vector2 spriteOffset;   // 스프라이트 상대 위치
    public Vector2 colliderOffset; // 콜라이더 중심점
    public Vector2 colliderSize;   // 콜라이더 크기
}

public class Boss : Enemy
{
    public BoxCollider2D col;
    public BossPhaseData phase2;
    
    [Header("Phase 1 Smash Pattern")]
    public GameObject smashWarningEffect; // 공격 범위 예고 이펙트 (빨간 원)
    public Transform groundAttackPos; // 공격 중심점 (바닥)
    public Vector2 groundAttackSize;  // 공격 범위
    
    [Header("Phase 1 Laser Pattern")]
    public Transform[] laserPositions; // 레이저 나갈 위치 3개 (위/중간/아래)
    public GameObject laserWarningPrefab;
    public GameObject laserPrefab; // 진짜 레이저 이펙트
    
    [Header("Phase 1 BladeFury Pattern")]
    public ProjectileType bladeType; // 칼날 투사체 종류
    public float bladeSpeed = 8f;
    
    [Header("Phase 2 Pattern 1")]
    public GameObject spikePrefab; // 가시 프리팹
    public GameObject warningPrefab; // 경고 프리팹 (작은 원)
    public float warningHeightOffset = 2.5f;
    
    [Header("Phase2 Full Spike Pattern")]
    public Transform[] spikeSpawnRoot;
    
    [Header("Phase 2 Ultimate")]
    public float ultimateDashSpeed = 0.05f; // 돌진 한 번에 걸리는 시간 (매우 짧게!)
    
    [Header("Skill cool")]
    public int phase1PatternCount = 3;
    int phase2PatternCount = 3;
    public float skillcool = 3f;
    
    public BossState phase = BossState.Phase1;
    
    bool isRunningPattern = false;

    protected override void Awake()
    {
        col =  GetComponent<BoxCollider2D>();
        base.Awake();
        enemyState = STATE.Attack;
    }

    private void Update()
    {
        if (phase == BossState.Phase1)
        {
            if (phase == BossState.Phase1 && !isRunningPattern)
            {
                if (phase1PatternCount == 0)
                {
                    StartCoroutine(Phase1_Pattern_BladeFury());
                    return;
                }
                int rand = UnityEngine.Random.Range(0, 2); // 0 or 1
                phase1PatternCount--;
                if (rand == 0)
                {
                    StartCoroutine(Phase1_Pattern_Smash());
                }
                else
                {
                    StartCoroutine(Phase1_Pattern_Laser());
                }
            }
        }
        if (phase == BossState.Phase2)
        {
            if (phase == BossState.Phase2 && !isRunningPattern)
            {
                if (phase1PatternCount == 0)
                {
                    StartCoroutine(Phase2_Pattern_BerserkDash());
                    return;
                }
                int rand = UnityEngine.Random.Range(0, 3); // 0 or 1
                phase1PatternCount--;
                if (rand == 0)
                {
                    StartCoroutine(Phase2_Pattern_FullGroundSpike());
                }
                else if(rand == 1)
                {
                    StartCoroutine(Phase2_Pattern_TrackingSpike());
                }
                else
                {
                    StartCoroutine(Phase2_Pattern_Dash());
                }
            }
        }
    }

    IEnumerator Phase1_Pattern_Smash()
    {
        isRunningPattern = true;
        GameObject warning = Instantiate(smashWarningEffect, groundAttackPos.position, Quaternion.identity);
        warning.GetComponent<WarningZone>().StartWarning(2.5f);
        yield return new WaitForSeconds(2.5f);
        
        // [데미지 판정] OverlapBoxAll 사용
        // attackPos(경고 이펙트 위치)를 중심으로 smashSize만큼 검사
        Collider2D[] hits = Physics2D.OverlapBoxAll(groundAttackPos.position, groundAttackSize, 0, LayerMask.GetMask("Player"));

        foreach (var hit in hits)
        {
            // 컨트롤러 가져와서 땅에 있는지 확인
            var playerController = hit.GetComponent<PlayerController>();
            if (playerController != null && playerController.IsGrounded)
            {
                hit.GetComponent<IDamaged>()?.TakeDamage(enemyDamage * 2f);
            }
        }
        StartCoroutine(PatternCooldownRoutine());
    }

    IEnumerator Phase1_Pattern_Laser()
    {
        isRunningPattern = true;
        
        // --- 1차 공격 (1, 3, 5) ---
        yield return LaserWave(new int[] { 0, 2, 4 }); // 인덱스

        // 짧은 딜레이
        yield return new WaitForSeconds(1f);

        // --- 2차 공격 (2, 4) ---
        yield return LaserWave(new int[] { 1, 3 });

        // --- 딜 타임 ---
        yield return new WaitForSeconds(2.0f); // 2초간 딜 타임

        // --- 마무리 ---
        StartCoroutine(PatternCooldownRoutine());
    }
    
    IEnumerator LaserWave(int[] indices)
    {
        // 1. 경고 생성 & 시동 걸기
        foreach (int i in indices)
        {
            GameObject warningGO = Instantiate(laserWarningPrefab, laserPositions[i].position, laserPositions[i].rotation);
            // 각각의 경고 스크립트한테 1.0초 뒤에 사라지라고 명령!
            warningGO.GetComponent<WarningZone>().StartWarning(1.0f);
        }
        
        // 2. 보스는 똑같이 1.0초 기다림
        yield return new WaitForSeconds(1.0f);
        
        // (이제 경고선들은 알아서 사라졌을 테니, Destroy 루프는 필요 없음!)

        // 3. 발사
        List<GameObject> lasers = new List<GameObject>();
        foreach (int i in indices)
        {
            lasers.Add(Instantiate(laserPrefab, laserPositions[i].position, laserPositions[i].rotation));
        }
        
        // 4. 레이저 보이는 시간
        yield return new WaitForSeconds(0.5f);
        
        // 5. 레이저 삭제
        foreach (var l in lasers) Destroy(l);
    }

    IEnumerator Phase1_Pattern_BladeFury()
    {
        Debug.Log("보스 페이즈1 패턴 3 시작");
        isRunningPattern = true;
        Debug.Log("필살기 준비!");
        yield return new WaitForSeconds(1.0f);
        for (int wave = 0; wave < 3; wave++)
        {
            // 5발 발사 (부채꼴)
            for (int i = 0; i < 5; i++)
            {
                // 각도 계산: -30도 ~ 30도 사이로 흩뿌리기
                // (기본 -90도(왼쪽)에서 살짝씩 비틀기)
                float angle = 180f + UnityEngine.Random.Range(-30f, 30f); 
                
                Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
                
                ProjectileManager.Instance.Fire(bladeType, Pos.position, dir, bladeSpeed, enemyDamage, gameObject.tag);
            }
            
            // 다음 웨이브까지 짧은 딜레이 (따-따-딱!)
            yield return new WaitForSeconds(0.3f); 
        }

        // 3. [그로기] (아까랑 동일)
        Debug.Log("보스 그로기!");
        yield return new WaitForSeconds(5.0f);
        
        // 4. [마무리]
        yield return new WaitForSeconds(skillcool * 2f);
        phase1PatternCount = 3;
        isRunningPattern = false;
    }

    IEnumerator PatternCooldownRoutine()
    {
        yield return new WaitForSeconds(skillcool);
        isRunningPattern = false;
    }
    
    protected override void OnDied()
    {
        if (phase == BossState.Phase1)
        {
            StartCoroutine(StartPhase2());
        }
        else // 2페이즈 때 죽었다면? -> 진짜 죽음
        {
            base.OnDied(); // 부모의 죽음 로직 실행
        }
    }

    IEnumerator StartPhase2()
    {
        sr.transform.localPosition = phase2.spriteOffset;
        col.offset = phase2.colliderOffset;
        col.size = phase2.colliderSize;
        
        Debug.Log("크아아악! 아직 안 끝났다!");
        phase = BossState.Phase2;
        enemyHP = 2000; // 풀피 부활!
        phase1PatternCount = 3;
        yield return new WaitForSeconds(3.0f); // 변신 시간
    }
    
    IEnumerator Phase2_Pattern_TrackingSpike()
    {
        isRunningPattern = true;

        for (int i = 0; i < 3; i++)
        {
            Vector3 playerPos = Player.Instance.transform.position;
            Vector3 groundPos = playerPos;

            // 1. 진짜 바닥 찾기 (플레이어 발밑)
            RaycastHit2D hit = Physics2D.Raycast(playerPos, Vector2.down, 10f, LayerMask.GetMask("Ground"));
            if (hit.collider != null)
            {
                groundPos = hit.point; 
            }

            // 2. 소환 위치와 경고 위치 설정
            // 가시가 솟아올랐을 때 발밑에 닿으려면 소환은 바닥에서 5칸 아래!
            Vector3 spawnPos = new Vector3(groundPos.x, groundPos.y - 3.0f, 0);
            // 경고는 가시가 솟구칠 최종 위치인 바닥(혹은 바닥에서 살짝 위)에 표시!
            // 묘화 말대로 소환 지점(spawnPos)에서 2.5칸 위면 딱 바닥 근처겠네?
            Vector3 warningPos = spawnPos + Vector3.up * 2.5f; 

            // 3. 경고 표시 생성 (2.5칸 위 위치에!)
            GameObject warning = Instantiate(warningPrefab, warningPos, Quaternion.identity);
            warning.GetComponent<WarningZone>().StartWarning(0.5f);

            yield return new WaitForSeconds(0.5f);

            // 4. 가시 소환 (5칸 아래 위치에!)
            Instantiate(spikePrefab, spawnPos, Quaternion.identity);
        
            yield return new WaitForSeconds(0.5f);
        }

        StartCoroutine(PatternCooldownRoutine());
    }
    
    IEnumerator Phase2_Pattern_FullGroundSpike()
    {
        isRunningPattern = true;

        List<Transform> points = new List<Transform>();

        foreach (Transform child in spikeSpawnRoot)
            points.Add(child);

        // 1. 경고 전부 표시
        foreach (var p in points)
        {
            Vector3 warningPos = p.position + Vector3.up * warningHeightOffset;
            GameObject warning = Instantiate(warningPrefab, warningPos, Quaternion.identity);
            warning.GetComponent<WarningZone>().StartWarning(0.6f);
        }

        // 2. 경고 대기
        yield return new WaitForSeconds(0.6f);

        // 3. 가시 전부 생성
        foreach (var p in points)
        {
            Instantiate(spikePrefab, p.position, Quaternion.identity);
        }

        // 4. 쿨타임
        StartCoroutine(PatternCooldownRoutine());
    }
    
    IEnumerator Phase2_Pattern_Dash()
    {
        isRunningPattern = true;
    
        // 1. 목표 위치 잡기 (플레이어 위치)
        Vector3 targetPos = Player.Instance.transform.position;
        // [중요] 돌진은 수평으로만! 바닥에 박히지 않게 보스의 현재 Y값 유지
        targetPos.y = transform.position.y; 

        // 2. 예고 기 모으기 (살짝 뒤로 빠지기)
        Vector3 startPos = transform.position;
        Vector3 dashDir = (targetPos - startPos).normalized; // 플레이어 방향
        Vector3 windUpPos = startPos - dashDir * 2f; // 방향의 반대(뒤)로 2칸!

        float elapsed = 0f;
        while (elapsed < 0.3f)
        {
            // 뒤로 빠질 때 벽이나 바닥에 박히지 않도록 Lerp!
            transform.position = Vector3.Lerp(startPos, windUpPos, elapsed / 0.3f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(0.15f); // 멈칫!

        // 3. 진짜 돌진! (앞으로 시원하게 튀어나가기)
        elapsed = 0f;
        Vector3 dashStartPos = transform.position; // 현재 뒤로 빠진 위치
        // 플레이어를 지나쳐서 7칸 정도 더 멀리 가도록 설정 (이게 포인트!)
        Vector3 finalTarget = dashStartPos + dashDir * (Vector3.Distance(dashStartPos, targetPos) + 7f);

        while (elapsed < 0.25f) // 0.25초 동안 초고속 돌진!
        {
            transform.position = Vector3.Lerp(dashStartPos, finalTarget, elapsed / 0.25f);
        
            // 공격 판정
            Collider2D hit = Physics2D.OverlapBox(Pos.position, BoxSize, 0, LayerMask.GetMask("Player"));
            if (hit != null)
            {
                hit.GetComponent<IDamaged>()?.TakeDamage(enemyDamage * 1.5f);
                // 관통 대쉬를 원하면 break를 빼고, 부딪히고 멈추길 원하면 넣으면 돼!
            }
        
            elapsed += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(0.8f);
        StartCoroutine(PatternCooldownRoutine());
    }
    
    IEnumerator Phase2_Pattern_BerserkDash()
    {
        isRunningPattern = true;

        // --- 묘화의 정밀 좌표 설정 ---
        float leftWall = -6.82f;   // 맵 왼쪽 끝
        float rightWall = 15f;  // 맵 오른쪽 끝
        float floorY = -3.95f;   // 맵 바닥
        float topY = 8f;        // 맵 천장

        for (int set = 0; set < 3; set++)
        {
        List<Vector2> starts = new List<Vector2>();
        List<Vector2> ends = new List<Vector2>();

        // 1. 왼쪽 벽 공격 3번 (확정)
        for (int i = 0; i < 3; i++) {
            starts.Add(new Vector2(UnityEngine.Random.Range(leftWall, leftWall + 3f), topY));
            ends.Add(new Vector2(UnityEngine.Random.Range(leftWall, leftWall + 3f), floorY));
        }

        // 2. 오른쪽 벽 공격 3번 (확정)
        for (int i = 0; i < 3; i++) {
            starts.Add(new Vector2(UnityEngine.Random.Range(rightWall - 3f, rightWall), topY));
            ends.Add(new Vector2(UnityEngine.Random.Range(rightWall - 3f, rightWall), floorY));
        }

        // 3. 바닥 대각선 공격 5번 (확정)
        for (int i = 0; i < 5; i++) {
            starts.Add(new Vector2(leftWall, UnityEngine.Random.Range(floorY + 0.95f, 0f)));
            ends.Add(new Vector2(rightWall, UnityEngine.Random.Range(floorY + 0.95f, 0f)));
        }

        // 4. 경로 무작위 셔플 (순서 섞기)
        for (int i = 0; i < starts.Count; i++) {
            int rand = UnityEngine.Random.Range(i, starts.Count);
            (starts[i], starts[rand]) = (starts[rand], starts[i]);
            (ends[i], ends[rand]) = (ends[rand], ends[i]);
        }

        // 5. 경고선 일괄 생성
        List<GameObject> warnings = new List<GameObject>();
        for (int i = 0; i < starts.Count; i++) {
            Vector2 dir = ends[i] - starts[i];
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            GameObject line = Instantiate(laserWarningPrefab, starts[i], Quaternion.Euler(0, 0, angle));
            line.transform.localScale = new Vector3(dir.magnitude, 1, 1);
            line.GetComponent<WarningZone>().StartWarning(1.2f); // 11번이라 예고 시간을 넉넉히!
            warnings.Add(line);
        }
        
        yield return new WaitForSeconds(1.2f); // 예고 시간 끝!

        // 🐺 여기서 묘화의 '절대 구역' 판정 들어간다!
        Vector2 pPos = Player.Instance.transform.position;
        bool isInsideDangerZone = false;

        // 1. 왼쪽/오른쪽 벽 구역 체크
        if ((pPos.x >= leftWall && pPos.x <= leftWall + 3f) || 
            (pPos.x >= rightWall - 3f && pPos.x <= rightWall))
        {
            isInsideDangerZone = true;
        }
        // 2. 바닥 대각선 구역 체크 (Y축 범위)
        else if (pPos.y >= -2.7f && pPos.y <= 0f)
        {
            isInsideDangerZone = true;
        }

        // 3. 구역 안에 있다면? 돌진 시작할 때 바로 아야!
        if (isInsideDangerZone)
        {
            Player.Instance.GetComponent<IDamaged>()?.TakeDamage(enemyDamage);
            Debug.Log("구역 판정으로 플레이어 저격 완료! ♥");
        }

        // 6. 11번 광속 돌진
        for (int i = 0; i < starts.Count; i++) {
            float elapsed = 0f;
            while (elapsed < ultimateDashSpeed) {
                elapsed += Time.deltaTime;
                transform.position = Vector2.Lerp(starts[i], ends[i], elapsed / ultimateDashSpeed);
                yield return null;
            }
            yield return new WaitForSeconds(0.02f);
        }
        yield return new WaitForSeconds(0.7f); // 세트 사이 정적
        }
        
        yield return new WaitForSeconds(skillcool * 2f);
        StartCoroutine(PatternCooldownRoutine());
    }
    
    protected void OnDrawGizmos()
    {
        //Gizmos.color = Color.red;
        //Gizmos.DrawWireCube(groundAttackPos.position, groundAttackSize);
    }
}
