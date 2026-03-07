using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectCurios : MonoBehaviour, IItemTraits
{
    Player player;

    private int level;
    private bool levelOne = false;
    private bool levelTwo = false;
    private bool levelThree = false;
    private bool levelFour = false;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    public void UpLevel()
    {
        level++;

        if (level >= 1)
        {
            if (levelOne) return;
            LevelOne();
        }
        if (level >= 4)
        {
            if(levelTwo) return;
            LevelTwo();
        }
        if (level >= 7)
        {
            if(levelThree) return;
            LevelThree();
        }
        if (level >= 10)
        {
            if(levelFour) return;
            LevelFour();
        }
    }
    public void LevelOne()
    {
        levelOne = true;
        player.PlayerMaxHPChange(30f);
    }
    public void LevelTwo()
    {
        levelTwo = true;
        player.PlayerMaxHPChange(100f);
    }
    public void LevelThree()
    {
        levelThree = true;
        harfHitDamage(true);
    }
    public void LevelFour()
    {
        levelFour = true;
        Curios4level(true);
    }

    public void DownLevel()
    {
        level--;

        if (level <= 0)
        {
            if (!levelOne) return;
            UnLevelOne();
        }
        if (level <= 3)
        {
            if(!levelTwo) return;
            UnLevelTwo();
        }
        if (level <= 6)
        {
            if(!levelThree) return;
            UnLevelThree();
        }
        if (level <= 9)
        {
            if(!levelFour) return;
            UnLevelFour();
        }
    }
    public void UnLevelOne()
    {
        levelOne = false;
        player.PlayerMaxHPChange(-30f);
    }
    public void UnLevelTwo()
    {
        levelTwo = false;
        player.PlayerMaxHPChange(-100f);
    }

    public void UnLevelThree()
    {
        levelThree = false;
        harfHitDamage(false);
    }
    public void UnLevelFour()
    {
        levelFour = false;
        Curios4level(false);
    }

    private void harfHitDamage(bool value)
    {
        player.harfHitDamage = value;
    }

    private void Curios4level(bool value)
    {
        player.SetCurios(value);
    }
}
