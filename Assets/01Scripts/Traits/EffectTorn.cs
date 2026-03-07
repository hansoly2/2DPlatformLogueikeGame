using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectTorn : MonoBehaviour
{
    private int level;
    private bool levelOne = false;

    public void UpLevel()
    {
        level++;

        if (level >= 1 && !levelOne)
        {
            LevelOne();
        }
    }
    public void LevelOne()
    {
        levelOne = true;
    }
    public void DownLevel()
    {
        level--;

        if (level <= 0 && levelOne)
        {
            UnLevelOne();
        }
    }
    public void UnLevelOne()
    {
        levelOne = false;
    }
}
