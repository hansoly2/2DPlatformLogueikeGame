using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashGhost : MonoBehaviour
{
    public float ghostDelay;
    private float ghostDelayTime;
    public GameObject ghost;
    public bool makeGhost;
    
    private SpriteRenderer playerSR;

    void Start()
    {
        this.ghostDelayTime = this.ghostDelay;
        playerSR = GetComponentInChildren<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if (this.makeGhost)
        {
            if (this.ghostDelayTime > 0)
            {
                this.ghostDelayTime -= Time.deltaTime;
            }
            else
            {
                // 1. 소환 위치를 자식 스프라이트의 '진짜' 월드 위치로 설정!
                GameObject currentGhost = Instantiate(this.ghost, playerSR.transform.position, playerSR.transform.rotation);
                
                SpriteRenderer ghostSR = currentGhost.GetComponent<SpriteRenderer>();
            
                if (ghostSR != null)
                {
                    ghostSR.sprite = playerSR.sprite;
                
                    // 방향도 자식의 '진짜' 크기를 따라가게!
                    currentGhost.transform.localScale = playerSR.transform.lossyScale;
                
                    ghostSR.color = new Color(0.5f, 0.5f, 1f, 0.6f);
                }

                this.ghostDelayTime = this.ghostDelay;
                //Destroy(currentGhost, 1f);
            }
        }
    }
}
