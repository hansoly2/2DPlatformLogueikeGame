using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerDash : MonoBehaviour
{
    private Rigidbody2D rig;
    private PlayerControllerManager playerControllerManager;
    private Player player;
    private Animator anims;

    public float dashSpeed = 12f;
    public static Vector3 dashPosition = Vector3.zero;
    private float dashTime = 0.2f;
    private float dashCoolTime = 0.8f;
    private int dashCount = 0;
    private bool isDash = true;


    private void Awake()
    {
        TryGetComponent<Rigidbody2D>(out rig);
        playerControllerManager = GetComponent<PlayerControllerManager>();
        player =  GetComponent<Player>();
        anims = GetComponentInChildren<Animator>(); 
        if (anims == null)
        {
            Debug.LogError("묘화야, 자식 오브젝트에 애니메이터가 없는 것 같아! 확인해줘! ㅠㅠ");
        }

        if (playerControllerManager == null)
        {
            Debug.LogError("PlayerControllerManager를 찾을 수 없습니다!");
        }
        StartCoroutine("DashCoolDown");
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Z))
            StartCoroutine("Dash");
    }

    IEnumerator Dash()
    {
        if (dashCount != 2 && playerControllerManager.currentState == PlayerState.Idle && isDash)
        {
            DashGhost ghostScript = GetComponent<DashGhost>();
            
            playerControllerManager.ChangeState(PlayerState.Dash);
            player.SetInvincible(true);
            ghostScript.makeGhost = true; // 🐺 "자, 이제 잔상을 그려라!"
            float originalGravity = 3f;
            rig.gravityScale = 0f;
            // 1. 방향 구하기 (오른쪽이면 1, 왼쪽이면 -1)
            // Scale이 양수면 오른쪽, 음수면 왼쪽
            float dirX = transform.localScale.x > 0 ? 1 : -1;
            // 2. 속도 적용
            rig.velocity = new Vector2(dirX * dashSpeed, 0f);
            yield return new WaitForSeconds(dashTime);
            ghostScript.makeGhost = false; // 🐺 "이제 잔상 그만!"
            player.SetInvincible(false);
            rig.velocity = new Vector2(0f, 0f);
            rig.gravityScale = originalGravity;
            playerControllerManager.SetIdle();
            dashCount++;
        }
    }

    IEnumerator DashCoolDown()
    {
        while (true)
        {
            yield return null;
            if (dashCount > 0 && dashCount < 2)
            {
                yield return new WaitForSeconds(dashCoolTime);
                dashCount = 0;
            }
            if (dashCount == 2)
            {
                isDash = false;
                yield return new WaitForSeconds(dashCoolTime);
                dashCount = 0;
                isDash = true;
            }
        }
    }
}
