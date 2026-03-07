using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectFortress : MonoBehaviour, IItemTraits
{
    private int level;
    private bool levelOne = false;
    private bool levelTwo = false;
    private bool levelThree = false;

    private float protective = 10f;
    private float protectiveTime = 15f;

    private float cooltime = 30f;

    private Player player;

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

    public void DownLevel()
    {
        level--;

        if (level < 1 && levelOne)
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

    public void LevelOne()
    {
        levelOne = true;
        StartCoroutine(Protective());  // ���� 1���� ��ȣ �ڷ�ƾ ����
    }

    public void LevelTwo()
    {
        levelTwo = true;
        player.harfHitDamage = true;  // ���� 2���� �ݸ� ���� ����
    }

    public void LevelThree()
    {
        levelThree = true;
        cooltime = 15f;  // ��Ÿ�� ����
        protective = 35f;  // ��ȣ ȿ�� ����
    }

    public void UnLevelOne()
    {
        levelOne = false;
    }

    public void UnLevelTwo()
    {
        levelTwo = false;
        player.harfHitDamage = false;  // ���� 2 ������ �ݸ� ���� �޴� ȿ�� ����
    }

    public void UnLevelThree()
    {
        levelThree = false;
        cooltime = 30f;  // �⺻ ��Ÿ������ ����
        protective = 10f;  // �⺻ ��ȣ ȿ���� ����
    }

    private IEnumerator Protective()
    {
        while (levelOne)
        {
            player.ApplyProtective(protective, protectiveTime);  // ��ȣ ȿ�� ����
            yield return new WaitForSeconds(cooltime);  // ��Ÿ�� ���� ���
        }
    }
}
