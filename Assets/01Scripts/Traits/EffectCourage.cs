using System.Collections;
using UnityEngine;

public class EffectCourage : MonoBehaviour, IItemTraits
{
    private bool levelOne = false;
    private bool levelTwo = false;
    private bool levelThree = false;

    Player player;
    Enemy enemy;
    private int level;
    private bool level2;
    private bool level3;

    private float cool;
    private float coolTime = 20f;
    private bool isCool;

    private float damage = 20f;

    private void Awake()
    {
        player = GetComponent<Player>();
        enemy = GetComponent<Enemy>();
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
    }

    public void DownLevel()
    {
        level--;

        if (level <= 1)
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
    }

    public void LevelOne()
    {
        levelOne = true;
        player.PlayerDamageChange(damage);
    }

    public void LevelTwo()
    {
        levelTwo = true;
        level2 = true;
    }

    public void LevelThree()
    {
        levelThree = true;
        level2 = false;
        level3 = true;
    }

    public void UnLevelOne()
    {
        levelOne = false;
        player.PlayerDamageChange(-damage);
    }

    public void UnLevelTwo()
    {
        levelTwo = false;
        level2 = false;
    }

    public void UnLevelThree()
    {
        levelThree = false;
        level2 = true;
        level3 = false;
    }


    private void OnEnable()
    {
        Enemy.OnMonsterHit += MonsterHit;
    }

    private void OnDisable()
    {
        Enemy.OnMonsterHit -= MonsterHit;
    }
    private void MonsterHit()
    {
        if (level2 || level3)
        {
            StartCoroutine(Courage());
        }
    }

    private IEnumerator Courage()
    {
        if (level2)
        {
            player.PlayerDamageChange((damage * 2));
            yield return new WaitForSeconds(10);
            player.PlayerDamageChange(-(damage * 2));
        }
        if (level3)
        {
            player.PlayerDamageChange(damage * 10);
            yield return new WaitForSeconds(10);
            player.PlayerDamageChange(-(damage * 10));
        }

    }

    private IEnumerator CoolTime()
    {
        if (isCool) yield break;
        yield return null;
        isCool = true;
        while (cool >= coolTime)
        {
            cool += Time.deltaTime;
        }
        isCool = false;
    }
}
