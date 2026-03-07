using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 플레이어의 모든 상태를 정의하는 Enum
public enum PlayerState
{
    Idle,       // 기본 상태 (이동, 점프, 공격, 대쉬, 스킬 모두 가능)
    Attack,     // 공격 중 (이동 불가)
    Dash,       // 대쉬 중 (무적, 이동 불가)
    Skill,      // 스킬 사용 중 (이동 불가)
    Hit,        // 피격(경직) 상태 (조작 불가)
    Dead        // 사망
}
public class PlayerControllerManager : MonoBehaviour
{
    public PlayerState currentState = PlayerState.Idle;
    // 다른 스크립트에서 이 값을 '읽어서' 이동 가능한지 판단함 (읽기 전용 프로퍼티)

    // 람다식(=>)을 써서 CurrentState가 Idle일 때만 true가 됨
    public bool isMove => currentState == PlayerState.Idle; 
    public bool isJump => currentState == PlayerState.Idle;
    
    // 공격 가능 여부 (Idle 상태일 때만 가능)
    public bool canAttack => currentState == PlayerState.Idle;


    // 상태를 변경하는 함수
    public void ChangeState(PlayerState newState)
    {
        // 이미 같은 상태라면 변경하지 않음
        if (currentState == newState) return;

        currentState = newState;
        Debug.Log($"상태 변경: {currentState}");
    }

    // 행동이 끝났을 때 다시 기본 상태(Idle)로 돌아오는 함수
    public void SetIdle()
    {
        ChangeState(PlayerState.Idle);
    }
}
