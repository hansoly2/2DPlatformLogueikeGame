using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectAbsolute : MonoBehaviour, IItemTraits
{
    private int level = 0;
    private bool levelOne = false;
    private bool levelTwo = false;
    private bool levelThree = false;
    private float time = 5f;
    private float coolDown = 30f;
    private float cool;
    private bool oneLevelOn;
    private bool X2Damage = false;

    private bool iscool;

    public LayerMask enemy;
    private float range = 3f;

    public void UpLevel()
    {
        level++;

        if (level >= 1)
        {
            if (levelOne) return;
            LevelOne();
        }
        if (level >= 3)
        {
            if (levelTwo) return;
            LevelTwo();
        }
        if (level >= 5)
        {
            if (levelThree) return;
            LevelThree();
        }
    }

    public void DownLevel()
    {
        level--;

        if (level < 1)
        {
            if(!levelOne) return;
            UnLevelOne();
        }
        if (level == 2)
        {
            if(!levelTwo) return;
            UnLevelTwo();
        }
        if (level == 4)
        {
            if(!levelThree) return;
            UnLevelThree();
        }
    }

    public void LevelOne()
    {
        levelOne = true;
        oneLevelOn = true;
    }

    public void LevelTwo()
    {
        levelTwo = true;
        time = 10f;
    }

    public void LevelThree()
    {
        levelThree = true;
        X2Damage = true;
    }

    public void UnLevelOne()
    {
        levelOne = false;
        oneLevelOn = false;
    }

    public void UnLevelTwo()
    {
        levelTwo = false;
        time = 5f;
    }

    public void UnLevelThree()
    {
        levelThree = false;
        X2Damage = false;
    }

    private void OnEnable()
    {
        PlayerAttack.OnAttacking += attackused;
    }

    private void OnDisable()
    {
        PlayerAttack.OnAttacking -= attackused;
    }

    private void attackused()
    {
        if (oneLevelOn)
        {
            if (!iscool)
            {
                cool = coolDown;
                StartCoroutine("Timer()");
                StartCoroutine("Absolute()");
            }
        }
    }

    private IEnumerator Absolute()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, range, enemy);
        foreach (var enemyCollider in enemies)
        {
            Enemy enemy = enemyCollider.GetComponent<Enemy>();
            if (enemy != null)
            {
                if (!enemy.HasFreeze())
                    enemy.SetFreeze(true, time, X2Damage);
                yield return null;
            }
        }
    }

    private IEnumerator Timer()
    {
        iscool = true;
        while (cool > 0.0f)
        {
            cool -= Time.deltaTime;
            yield return null;
        }

        iscool = false;
    }
}
