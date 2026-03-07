using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class StageManager : MonoBehaviour
{
    [SerializeField] private GameObject BoxObj;
    
    UIManager uiManager;
    
    private Portal portal;
    private Enemy[] enemy;
    private int enemyCount;

    private void Awake()
    {
        portal = FindAnyObjectByType<Portal>();
        uiManager = FindObjectOfType<UIManager>();
    }

    private void Start()
    {
        enemy = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        enemyCount = enemy.Length;
        Debug.Log($"Stage Manager - Enemy Found / {enemyCount} 마리");
        uiManager.UpdateEnemyText(enemyCount);
        
        if (BoxObj != null) 
        {
            BoxObj.SetActive(false);
        }
    }

    private void OnEnable()
    {
        Enemy.OnMonsterDied += EnemyCount;
    }

    private void OnDisable()
    {
        Enemy.OnMonsterDied -= EnemyCount;
    }

    private void EnemyCount()
    {
        if(enemyCount != 0) enemyCount--;
        uiManager.UpdateEnemyText(enemyCount);
        if (enemyCount == 0) ClearStage();
    }

    private void ClearStage()
    {
        portal.openPortal();
        if (BoxObj != null)
        {
            BoxObj.SetActive(true);
            Debug.Log("StageManager - ClearStage함수 실행 완료 박스 소환 완료");
        }
    }
}
