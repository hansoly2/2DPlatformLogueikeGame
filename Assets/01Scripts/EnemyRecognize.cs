using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRecognize : MonoBehaviour
{
    private Rigidbody2D rig;
    private Enemy enemyObj;

    private void Awake()
    {
        enemyObj = GetComponentInParent<Enemy>();
        if (enemyObj == null)
        {
            Debug.LogError("부모에게서 Enemy 스크립트를 찾을 수 없습니다!", gameObject);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (enemyObj == null) return; // parentEnemy가 없으면 아무것도 하지 않음

        if (collision.CompareTag("Player"))
        {
            Transform player = collision.transform;

            // 1. [수직 체크] 플레이어가 나와 비슷한 높이에 있나?
            // (y좌표 차이가 1.0f보다 작을 때만 인식)
            if (Mathf.Abs(player.position.y - transform.position.y) > 2.0f)
            {
                // 너무 높거나 낮아서 못 봄!
                return;
            }

            // 2. [장애물 체크] 나와 플레이어 사이에 벽이 있나?
            Vector2 dirToPlayer = (player.position - transform.position).normalized;
            float distToPlayer = Vector2.Distance(player.position, transform.position);
            
            // "Ground" 레이어만 감지하도록 LayerMask 설정
            int layerMask = LayerMask.GetMask("Ground");
            RaycastHit2D hit = Physics2D.Raycast(transform.position, dirToPlayer, distToPlayer, layerMask);

            if (hit.collider != null)
            {
                // 레이저가 플레이어한테 닿기 전에 벽에 먼저 맞음! (못 봄)
                return;
            }

            // 모든 관문 통과! 발견!
            enemyObj.OnPlayerRecognized(player);
        }
    }
    
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (enemyObj == null) return;

        if (collision.CompareTag("Player"))
        {
            // 부모 Enemy에게 플레이어를 '놓쳤다'고 알려줍니다.
            enemyObj.OnPlayerLost();
        }
    }
}