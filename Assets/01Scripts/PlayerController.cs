using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 5f;
    [SerializeField]
    private float jumpSpeed = 12f;
    
    private Vector3 moveDelta;
    private Animator anims;
    private GameObject obj;
    private SpriteRenderer SR;
    
    private static int animsParam_IsRun = Animator.StringToHash("IsRun");

    private void Awake()
    {
        TryGetComponent<Animator>(out anims);
        TryGetComponent<SpriteRenderer>(out SR);
    }

    private void Update()
    {
        moveDelta.x = Input.GetAxisRaw("Horizontal");
        moveDelta.y = 0f;
        moveDelta.z = 0f;
        moveDelta.Normalize();
        
        if(moveDelta.x < 0)
            SR.flipX = true;
        if(moveDelta.x > 0)
            SR.flipX = false;
        transform.position += moveDelta * (moveSpeed * Time.deltaTime);
        anims.SetBool(animsParam_IsRun, moveDelta != Vector3.zero);
    }
}
