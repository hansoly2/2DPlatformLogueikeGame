using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarningZone : MonoBehaviour
{
    private SpriteRenderer sr; // 색깔 바꿀 스프라이트
    
    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.color = new Color(1, 0, 0, 0); // 처음엔 완전 투명한 빨간색
    }
    
    // 주인이 누구인지, 얼마나 오래 깜빡일지 설정
    public void StartWarning(float duration)
    {
        StartCoroutine(WarningRoutine(duration));
    }

    IEnumerator WarningRoutine(float duration)
    {
        float timer = 0f;
        float frequency = 5f; // 초기 깜빡임 속도

        while (timer < duration)
        {
            timer += Time.deltaTime;
            
            // 시간이 지날수록 주파수(속도)를 높임!
            // (예: 5 -> 20까지 빨라짐)
            frequency += Time.deltaTime * 10f; 

            float alpha = Mathf.Abs(Mathf.Sin(timer * frequency));
            sr.color = new Color(1, 0, 0, alpha);
            
            yield return null;
        }
        
        Destroy(gameObject);
    }
}
