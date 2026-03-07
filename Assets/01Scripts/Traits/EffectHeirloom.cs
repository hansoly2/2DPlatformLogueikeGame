using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectHeirloom : MonoBehaviour, IItemTraits
{
    private int level;
    private bool levelOne = false;
    private bool levelTwo = false;
    private bool levelThree = false;

    private float shieldcool = 30f;

    Player player;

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
        StartCoroutine(Shield());
    }
    public void LevelTwo()
    {
        levelTwo = true;
        player.shieldPlusDamage = false;
    }

    public void LevelThree()
    {
        levelThree = true;
        shieldcool = 15f;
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
        player.shieldPlusDamage = false;
    }

    public void UnLevelThree()
    {
        levelThree = false;
        shieldcool = 30f;
    }

    private IEnumerator Shield()
    {
        while (levelOne)
        {
            player.shield = true;
            yield return new WaitForSeconds(shieldcool);
        } 
    }
}
