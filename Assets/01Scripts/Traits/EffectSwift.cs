using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectSwift : MonoBehaviour
{
    private int level;
    private bool levelOne = false;
    private bool levelTwo = false;
    private bool levelThree = false;
    private bool levelFour = false;
    private bool levelFive = false;

    public GameObject playerObject;
    private Player player;
    private float attackSpeed = 1;
    private float moveSpeed = 0.5f;
    private int stack = 0;
    private float realtime;
    private float time = 10f;
    private bool iscool = false;

    private bool one = false;
    private bool three = false;
    private bool four = false;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    public void UpLevel()
    {
        level++;

        if (level >= 1 && !levelOne)
        {
            LevelOne();
        }
        if (level >= 4 && !levelTwo)
        {
            LevelTwo();
        }
        if (level >= 7 && !levelThree)
        {
            LevelThree();
        }
        if(level >= 10 && !levelFour)
        {
            LevelFour();
        }
        if(level >= 14 && !levelFive)
        {
            LevelFive();
        }
    }
    public void LevelOne()
    {
        levelOne = true;
        one = true;
    }
    public void LevelTwo()
    {
        levelTwo = true;
        attackSpeed = 2f;
        moveSpeed = 1f;
    }

    public void LevelThree()
    {
        levelThree = true;
        three = true;
    }
    public void LevelFour()
    {
        levelFour = true;
        four = true;
    }
    public void LevelFive()
    {
        levelFive = true;
        attackSpeed = 10f;
        moveSpeed = 5f;
    }
    public void DownLevel()
    {
        level--;

        if (level <= 0 && levelOne)
        {
            UnLevelOne();
        }
        if (level < 4 && levelTwo)
        {
            UnLevelTwo();
        }
        if (level < 7 && levelThree)
        {
            UnLevelThree();
        }
        if(level < 10 && levelFour)
        {
            UnLevelFour();
        }
        if(level < 14 && levelFive)
        {
            UnLevelFive();
        }
    }
    public void UnLevelOne()
    {
        levelOne = false;
        one = false;
    }
    public void UnLevelTwo()
    {
        levelTwo = false;
        attackSpeed = 1f;
        moveSpeed = 0.5f;
    }

    public void UnLevelThree()
    {
        levelThree = false;
        three = false;
    }
    public void UnLevelFour()
    {
        levelFour = false;
        four = false;
    }
    public void UnLevelFive()
    {
        levelFive = false;
        attackSpeed = 2f;
        moveSpeed = 1f;
    }

    private void Update()
    {
        if (stack != 0)
        {
            player.PlayerAttackSpeedChange(attackSpeed * stack);
            player.PlayerMoveSpeedChange(moveSpeed * stack);
        }

        if (three)
        {
            if (four)
            {
                if(stack >= 5)
                {
                    player.PlayerDamageChange(30f);
                }
            }
            else if(stack >= 5)
            {
                player.PlayerDamageChange(10f);
            }
        }
    }

    private void OnEnable()
    {
        PlayerAttack.OnAttacking += UpStack;
    }

    private void OnDisable()
    {
        PlayerAttack.OnAttacking -= UpStack;
    }

    private void UpStack()
    {
        if (one)
        {
            if(stack <= 5)
            {
                stack++;
            }
            if (stack == 5) return;
            if (iscool)
            {
                realtime = 0f;
            }
            else
            {
                StartCoroutine("Timer()");
            }
        }
    }

    private IEnumerator Timer()
    {
        iscool = true;
        while (realtime < 0.0f)
        {
            realtime -= Time.deltaTime;
            yield return null;
        }
        iscool = false;
        stack = 0;
    }
}
