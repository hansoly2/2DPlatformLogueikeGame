using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectGod : MonoBehaviour
{
    private int level;
    private bool levelOne = false;

    Player player;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    public void UpLevel()
    {
        level++;

        if(level >= 2 && !levelOne)
        {
            LevelOne();
        }
    }
    public void LevelOne()
    {
        levelOne = true;
        player.PlayerAttackSpeedChange(100f);
        player.PlayerCooldownReductionChange(100f);
        player.PlayerDamageChange(10000f);
        player.PlayerMaxHPChange(1000f);
        player.PlayerMoveSpeedChange(10f);
    }
    public void DownLevel()
    {
        level--;

        if(level < 2 && levelOne)
        {
            UnLevelOne();
        }
    }
    public void UnLevelOne()
    {
        levelOne = false;
        player.PlayerAttackSpeedChange(-100f);
        player.PlayerCooldownReductionChange(-100f);
        player.PlayerDamageChange(-10000f);
        player.PlayerMaxHPChange(-1000f);
        player.PlayerMoveSpeedChange(-10f);
    }
}
