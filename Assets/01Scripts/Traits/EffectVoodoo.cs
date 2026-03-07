using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectVoodoo : MonoBehaviour
{
    private int level;
    private bool levelOne = false;
    private bool levelTwo = false;
    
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
        if (level >= 2 && !levelTwo)
        {
            LevelTwo();
        }
    }
    public void LevelOne()
    {
        levelOne = true;
    }
    public void LevelTwo()
    {
        levelTwo = true;
        player.undying = true;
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
    }
    public void UnLevelOne()
    {
        levelOne = false;
    }
    public void UnLevelTwo()
    {
        levelTwo = false;
        player.undying = false;
    }
}
