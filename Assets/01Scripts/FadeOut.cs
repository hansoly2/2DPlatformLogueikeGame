using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeOut : MonoBehaviour
{
    private SpriteRenderer sr;
    private Color color;
    public float fadeSpeed = 3f; // 🐺 사라지는 속도야! 숫자가 클수록 빨리 사라져.

    void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        color = sr.color;
        // 시작할 때 잔상을 살짝 투명하게 만들고 싶으면 0.5f 정도로 해봐!
        color.a = 0.6f; 
        sr.color = color;
    }

    void Update()
    {
        // 매 프레임마다 알파값(a)을 깎아내려!
        color.a -= Time.deltaTime * fadeSpeed;
        sr.color = color;

        // 완전히 투명해지면 스스로 소멸!
        if (color.a <= 0)
        {
            Destroy(gameObject);
        }
    }
}
