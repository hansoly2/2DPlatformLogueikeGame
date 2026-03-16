using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class AnimHash
{
    // --- 공통 파라미터 ---
    public static readonly int Run = Animator.StringToHash("Run");
    public static readonly int Jump = Animator.StringToHash("Jump");
    public static readonly int Fall = Animator.StringToHash("Fall");
    public static readonly int Dash = Animator.StringToHash("Dash");
    public static readonly int Hit = Animator.StringToHash("Hit");
    public static readonly int Death = Animator.StringToHash("Death");

    // --- 공격 및 스킬 ---
    public static readonly int Attack = Animator.StringToHash("Attack");
    public static readonly int Shield = Animator.StringToHash("Shield");
    public static readonly int Skill1 = Animator.StringToHash("Skill1");
    public static readonly int Skill2Start = Animator.StringToHash("Skill2 Start");
    public static readonly int Skill2End = Animator.StringToHash("Skill2 End");
    
    // --- 보스 ---
    public static readonly int Pattern1 = Animator.StringToHash("Pattern1");
    public static readonly int Pattern2 = Animator.StringToHash("Pattern2");
    public static readonly int Pattern3 = Animator.StringToHash("Pattern3");
    
    // --- 상자 ---
    public static readonly int Common = Animator.StringToHash("Common");
    public static readonly int Rare = Animator.StringToHash("Rare");
    public static readonly int Unique = Animator.StringToHash("Unique");
    public static readonly int Legend = Animator.StringToHash("Legend");
}
