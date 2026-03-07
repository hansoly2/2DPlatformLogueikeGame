using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectWeapon : MonoBehaviour
{
    private int level;
    private bool levelOne = false;
    private bool levelTwo = false;
    private bool levelThree = false;
    private bool levelFour = false;
    private bool levelFive = false;

    private float damage = 10f;
    private float cool = 10f;
    private bool isCool = false;

    Player player;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    private void OnEnable()
    {
        PlayerAttack.OnAttacking += AttackCheck;
    }
    private void OnDisable()
    {
        PlayerAttack.OnAttacking -= AttackCheck;
    }

    public void UpLevel()
    {
        level++;

        if (level >= 1 && !levelOne)
        {
            LevelOne();
        }
        if (level >= 3 && !levelTwo)
        {
            LevelTwo();
        }
        if (level >= 5 && !levelThree)
        {
            LevelThree();
        }
        if (level >= 10 && !levelFour)
        {
            LevelFour();
        }
        if (level >= 12 && !levelFive)
        {
            LevelFive();
        }
    }
    public void LevelOne()
    {
        levelOne = true;
        player.PlayerDamageChange(damage);
    }
    public void LevelTwo()
    {
        levelTwo = true;
    }

    public void LevelThree()
    {
        levelThree = true;
    }
    public void LevelFour()
    {
        levelFour = true;
    }
    public void LevelFive()
    {
        levelFive = true;
        cool = 0f;
    }
    public void DownLevel()
    {
        level--;

        if (level <= 0 && levelOne)
        {
            UnLevelOne();
        }
        if (level < 3 && levelTwo)
        {
            UnLevelTwo();
        }
        if (level < 5 && levelThree)
        {
            UnLevelThree();
        }
        if(level < 10 && levelFour)
        {
            UnLevelFour();
        }
        if( level < 12 && levelFive)
        {
            UnLevelFive();
        }
    }
    public void UnLevelOne()
    {
        levelOne = false;
        player.PlayerDamageChange(-damage);
    }
    public void UnLevelTwo()
    {
        levelTwo = false;
    }

    public void UnLevelThree()
    {
        levelThree = false;
    }
    public void UnLevelFour()
    {
        levelFour = false;
    }
    public void UnLevelFive()
    {
        levelFive = false;
        cool = 10f;
    }

    private void AttackCheck()
    {
        if (levelTwo)
        {
            StartCoroutine(UpDamage());
        }
    }

    private IEnumerator UpDamage()
    {
        if (isCool) yield break;
        isCool = true;
        if (levelFive)
        {
            player.PlayerDamageChange(damage * 30f);
        }
        else if (levelFour)
        {
            player.PlayerDamageChange(damage * 20f);
        }
        else if (levelThree)
        {
            player.PlayerDamageChange(damage * 2f);
        }
        else
            player.PlayerDamageChange(damage);
        yield return new WaitForSeconds(cool);
        isCool = false;
    }
}
