using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spike : MonoBehaviour
{
    public float damage = 20f;
    
    public float riseHeight = 1.5f;
    public float riseTime = 0.2f;
    public float stayTime = 0.5f;

    Vector3 startPos;
    Vector3 endPos;
    
    void Start()
    {
        startPos = transform.position;
        endPos = startPos + Vector3.up * riseHeight;

        transform.position = startPos;
        StartCoroutine(RiseRoutine());
    }

    IEnumerator RiseRoutine()
    {
        float t = 0f;

        // 올라오기
        while (t < riseTime)
        {
            t += Time.deltaTime;
            float ratio = t / riseTime;
            transform.position = Vector3.Lerp(startPos, endPos, ratio);
            yield return null;
        }

        transform.position = endPos;

        // 유지
        yield return new WaitForSeconds(stayTime);

        Destroy(gameObject);
    }
    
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
