using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class EffectRelic : MonoBehaviour
{
    private int level;
    private bool levelOne = false;
    private bool levelTwo = false;
    private bool levelThree = false;

    private float aTime = 10f;

    Player player;

    private float heal = 3f;
    private float healCool = 30f;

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
        StartCoroutine(Heal());
    }
    public void LevelTwo()
    {
        levelTwo = true;
    }

    public void LevelThree()
    {
        levelThree = true;
        heal = 5f;
        healCool = 15f;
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
        heal = 3f;
        healCool = 30f;
    }

    private IEnumerator Heal()
    {
        while (levelOne)
        {
            player.PlayerCurHPChange(heal);
            player.PlayerDamageChange(10f);
            StartCoroutine(Timer());
            yield return new WaitForSeconds(healCool);
        }
    }
    private IEnumerator Timer()
    {
        yield return new WaitForSeconds(aTime);
        player.PlayerDamageChange(-10f);
    }
}
