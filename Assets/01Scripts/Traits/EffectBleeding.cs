using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectBleeding : MonoBehaviour, IItemTraits
{
    private int level = 0;
    private float duration = 6f;
    private float damage = 5;
    private float coolDown = 30f;
    private float cool;
    private bool plusDamage;

    private bool levelOne = false;
    private bool levelTwo = false;
    private bool levelThree = false;

    private bool iscool;
    private bool oneLevelOn = false;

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
        if (level >= 2)
        {
            if(levelTwo) return;
            LevelTwo();
        }
        if (level >= 3)
        {
            if(levelThree) return;
            LevelThree();
        }
    }

    public void DownLevel()
    {
        level--;

        if (level <= 0)
        {
            if (!levelOne) return;
            UnLevelOne();
        }
        if (level == 1)
        {
            if(!levelTwo) return;
            UnLevelTwo();
        }
        if (level == 2)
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
        duration = 10f;
    }

    public void LevelThree()
    {
        levelThree = true;
        plusDamage = true;
    }

    public void UnLevelOne()
    {
        levelOne = false;
        oneLevelOn = false;
    }

    public void UnLevelTwo()
    {
        levelTwo = false;
        duration = 6f;
    }

    public void UnLevelThree()
    {
        levelThree = false;
        plusDamage = false;
    }


    private void OnEnable()
    {
        PlayerAttack.OnAttacking += skilused;
    }

    private void OnDisable()
    {
        PlayerAttack.OnAttacking -= skilused;
    }

    private void skilused()
    {
        if (oneLevelOn)
        {
            if (!iscool)
            {
                cool = coolDown;
                StartCoroutine("Timer()");
                StartCoroutine("Bleeding()");
            }
        }
    }

    private IEnumerator Bleeding()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, range, enemy);
        foreach (var enemyCollider in enemies)
        {
            Enemy enemy = enemyCollider.GetComponent<Enemy>();
            if (enemy != null)
            {
                if (!enemy.HasBlood())
                    enemy.SetBleeding(true, duration, damage, plusDamage);
            }
        }
        yield return null;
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
