using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 5f;
    [SerializeField]
    private float jumpSpeed = 5f;
    
    private Vector3 moveDelta;
    private Animator anims;
    private GameObject obj;
    private SpriteRenderer SR;
    private Rigidbody2D rig;
    private Vector2 jumpVelocity

    private int isJump;
    
    private static int animsParam_IsRun = Animator.StringToHash("IsRun");
    private static int animsParam_IsFall = Animator.StringToHash("IsFall");

    private void Awake()
    {
        TryGetComponent<Animator>(out anims);
        TryGetComponent<SpriteRenderer>(out SR);
        TryGetComponent<Rigidbody2D>(out rig);
    }

    private void Update()
    {
        rig.velocity = Vector2.zero;
        
        moveDelta = Vector3.zero;
        
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.LeftArrow))
        {
            anims.SetBool(animsParam_IsRun, true);
        }
        else
        {
            anims.SetBool(animsParam_IsRun, false);
        }
        
        
        if (Input.GetAxisRaw("Horizontal") < 0)
        {
            moveDelta = Vector3.left;
            SR.flipX = true;
        }

        if (Input.GetAxisRaw("Horizontal") > 0)
        {
            moveDelta = Vector3.right;
            SR.flipX = false;
        }
        transform.position += moveDelta * (moveSpeed * Time.deltaTime);
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isJump < 2)
            {
                anims.Play("PlayerJump");
                jumpVelocity = new Vector2(0, jumpSpeed);
                rig.AddForce(jumpVelocity, ForceMode2D.Impulse);
                isJump++;
            }
        }

        if (rig.velocity.y < jumpVelocity.y)
        {
            anims.SetBool(animsParam_IsFall, true);
        }
        else if(rig.velocity.y == 0)
            anims.SetBool(animsParam_IsFall, false);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.CompareTag("Ground"))
            isJump = 0;
    }
}