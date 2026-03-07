using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectLoot : MonoBehaviour
{
    private int level;
    private bool levelOne = false;
    private bool levelTwo = false;
    private bool levelThree = false;

    // 적 죽였을때 전리품 드랍 만든 후 만들기

    public void UpLevel()
    {
        level++;

        if (level >= 1 && !levelOne)
        {
            LevelOne();
        }
        if (level >= 1 && !levelTwo)
        {
            LevelTwo();
        }
        if (level >= 1 && !levelThree)
        {
            LevelThree();
        }
    }
    public void LevelOne()
    {
        levelOne = true;
    }
    public void LevelTwo()
    {
        levelTwo = true;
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
        if (level <= 1 && levelTwo)
        {
            UnLevelTwo();
        }
        if (level <= 2 && levelThree)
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
}
