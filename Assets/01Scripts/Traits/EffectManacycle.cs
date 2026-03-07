using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectManacycle : MonoBehaviour
{
    private int level;
    private bool levelOne = false;
    private bool levelTwo = false;
    private bool levelThree = false;

    private bool isPlusDamage = false;

    private float cooldownReduction = 30f;

    Player player;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    private void OnEnable()
    {
        PlayerAttack.OnAttacking += PlayerAttacking;
    }

    private void OnDisable()
    {
        PlayerAttack.OnAttacking -= PlayerAttacking;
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
    }
    public void LevelOne()
    {
        levelOne = true;
        player.PlayerCooldownReductionChange(cooldownReduction);
    }
    public void LevelTwo()
    {
        levelTwo = true;
        //�÷��̾� ��ų ������ ����
    }

    public void LevelThree()
    {
        levelThree = true;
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
    }
    public void UnLevelOne()
    {
        levelOne = false;
    }
    public void UnLevelTwo()
    {
        levelTwo = false;
    }

    public void UnLevelThree()
    {
        levelThree = false;
    }

    private void PlayerAttacking()
    {
        if (levelThree)
        {
            StartCoroutine(PlusDamage());
        }
    }

    private IEnumerator PlusDamage()
    {
        if (isPlusDamage) yield break;
        isPlusDamage = true;
        player.PlayerDamageChange(250f);
        yield return new WaitForSeconds(10f);
        player.PlayerDamageChange(-250f);
        isPlusDamage=false;
    }
}
