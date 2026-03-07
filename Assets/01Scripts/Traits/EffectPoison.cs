using System.Collections;
using UnityEngine;

public class EffectPoison : MonoBehaviour
{
    private int level = 0;
    private float duration = 6f;
    private float elapsed;
    private float Interval = 1f;
    private float damage = 5;
    private float coolDown = 30f;
    private float cool;

    private bool iscool;
    private bool oneLevelOn = false;

    public LayerMask enemy;
    private float range = 3f;

    private bool levelOne = false;
    private bool levelTwo = false;
    private bool levelThree = false;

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
        oneLevelOn = true;
    }
    public void LevelTwo()
    {
        levelTwo = true;
        Interval = 0.5f;
    }

    public void LevelThree()
    {
        levelThree = true;
        damage *= 3;
        Interval = 0.1f;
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
        oneLevelOn = false;
    }
    public void UnLevelTwo()
    {
        levelTwo = false;
        Interval = 1f;
    }

    public void UnLevelThree()
    {
        levelThree = false;
        damage /= 3;
        Interval = 1f;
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
                StartCoroutine("Poison()");
            }
        }
    }

    private IEnumerator Poison()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, range, enemy);
        foreach (var enemyCollider in enemies)
        {
            Enemy enemy = enemyCollider.GetComponent<Enemy>();
            if (enemy != null)
            {
                if (!enemy.HasPoison())
                    enemy.SetPoison(true, duration, damage, Interval);
            }
        }
        yield return null;
    }

    private IEnumerator Timer()
    {
        iscool = true;
        while(cool > 0.0f)
        {
            cool -= Time.deltaTime;
            yield return null;
        }

        iscool = false;
    }


}
