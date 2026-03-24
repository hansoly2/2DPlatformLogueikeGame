using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{
    public delegate void PlayerEvent(float damage);
    public static event PlayerEvent OnPlayerHit;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpSpeed;

    private Vector3 moveDelta;
    private Animator anims;
    private GameObject obj;
    private SpriteRenderer SR;
    private Rigidbody2D rig;
    private Vector2 jumpVelocity;
    private BoxCollider2D boxCol;
    private PlayerControllerManager playerControllerManager;
    private Player player;

    public bool IsGrounded;


    private int jumpCount;

    private void Awake()
    {
        anims = GetComponentInChildren<Animator>(); 
        if (anims == null)
        {
            Debug.LogError("묘화야, 자식 오브젝트에 애니메이터가 없는 것 같아! 확인해줘! ㅠㅠ");
        }
        SR = GetComponentInChildren<SpriteRenderer>();
        TryGetComponent<Rigidbody2D>(out rig);
        playerControllerManager = GetComponent<PlayerControllerManager>();
        player = GetComponent<Player>();

        if (playerControllerManager == null)
        {
            Debug.LogError("PlayerControllerManager를 찾을 수 없습니다!");
        }
    }

    private void Update()
    {
        moveSpeed = Player.Instance.MoveSpeed;
        MovePos();
        Jump();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void MovePos()
    {
        moveDelta = Vector3.zero;
        float inputX = Input.GetAxisRaw("Horizontal");
        anims.SetBool(AnimHash.Run, false);

        // 현재 크기의 절댓값 (예: 3.5) 가져오기
        float absScaleX = Mathf.Abs(transform.localScale.x);
        float scaleY = transform.localScale.y;
        float scaleZ = transform.localScale.z;

        if (inputX < 0) // 왼쪽
        {
            moveDelta = Vector3.left;
            PlayerDash.dashPosition = moveDelta;
            
            // X축만 뒤집기 (왼쪽 보니까 -3.5)
            // (이미지가 원래 왼쪽 보는 그림이면 양수, 오른쪽 보는 그림이면 음수)
            // 보통 오른쪽 보는 게 기본이니까 -absScaleX
            transform.localScale = new Vector3(-absScaleX, scaleY, scaleZ);
            anims.SetBool(AnimHash.Run, true);
        }
        else if (inputX > 0) // 오른쪽
        {
            moveDelta = Vector3.right;
            PlayerDash.dashPosition = moveDelta;
            
            // 오른쪽 보니까 +3.5
            transform.localScale = new Vector3(absScaleX, scaleY, scaleZ);
            anims.SetBool(AnimHash.Run, true);
        }
    }

    public void Move()
    {    
        if (playerControllerManager.isMove)
        {
            // 1. 가려는 방향 (x축만 확인)
            float dirX = moveDelta.x > 0 ? 1 : (moveDelta.x < 0 ? -1 : 0);

            // 2. 움직일 때만 벽 검사
            if (dirX != 0)
            {
                // 허리춤에서 레이저 쏘기 (길이 0.5f 조절 필요)
                Vector2 origin = transform.position + Vector3.down * 0.9f;
                RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.right * dirX, 0.35f, LayerMask.GetMask("Ground"));

                // 3. 벽에 닿았으면 이동 취소 (X축만 0으로)
                if (hit.collider != null)
                {
                    moveDelta.x = 0; 
                }
            }

            // 4. 진짜 이동
            transform.position += moveDelta * (Player.Instance.MoveSpeed * Time.deltaTime);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            if (other.contacts[0].normal.y > 0.5f) // 발바닥으로 밟음
            {
                IsGrounded = true;
            }
            jumpCount = 0;
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.LeftArrow))
            {
                anims.SetBool(AnimHash.Run, true);
            }
            else
            {
                anims.SetBool(AnimHash.Run, false);
                anims.SetBool(AnimHash.Fall, false);
            }
            
        }

    }
    private void Jump()
    {
        if (Input.GetKeyDown(KeyCode.X) && playerControllerManager.isJump)
        {
            if (jumpCount < 2)
            {
                anims.SetBool(AnimHash.Jump, true);
                IsGrounded = false;
                rig.velocity = Vector2.zero;
                jumpVelocity = new Vector2(0, jumpSpeed);
                rig.AddForce(jumpVelocity, ForceMode2D.Impulse);
                jumpCount++;
            }
            if (jumpVelocity.y < 9)
            {
                anims.SetBool(AnimHash.Jump, false);
                anims.SetBool(AnimHash.Fall, true);
            }
        }
    }

    private void OnDrawGizmos()
    {
        // 1. 현재 보고 있는 방향 (입력 없을 땐 마지막 방향 or 오른쪽)
        // (moveDelta가 0이면 오른쪽으로 그림)
        float dirX = moveDelta.x != 0 ? (moveDelta.x > 0 ? 1 : -1) : 1; 

        // 2. 시작점 (허리춤)
        Vector3 origin = transform.position + Vector3.down * 0.9f;
        
        // 3. 끝점 (길이 0.5f)
        Vector3 dest = origin + (Vector3.right * dirX * 0.35f);

        // 4. 그리기!
        Gizmos.color = Color.red;
        Gizmos.DrawLine(origin, dest);
    }
}