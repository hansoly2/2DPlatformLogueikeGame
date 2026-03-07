using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Laser : MonoBehaviour
{
    public float damage = 20f; // 레이저 데미지

    // 생성되고 0.5초 동안만 판정 (바로 사라지니까)
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<IDamaged>()?.TakeDamage(damage);
            
            // 한 번만 맞게 하려면? -> 여기서 콜라이더를 꺼버리거나, 맞은 플레이어를 리스트에 기록
            // (근데 레이저는 보통 지속 데미지니까 그냥 둬도 괜찮아)
        }
    }
}