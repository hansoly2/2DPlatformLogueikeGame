using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Box : MonoBehaviour
{
    public GameObject droppedItemPrefab;
    public Transform dropPoint;
    private bool hasDropped = false;
    private List<GameObject> spawnedItems = new List<GameObject>();
    
    public GameObject goldPrefab; // 골드 프리팹
    public GameObject gemPrefab;  // 마석 프리팹
    
    // 드롭할 개수 (랜덤 범위)
    public int minGold = 30, maxGold = 50;
    public int minGem = 15, maxGem = 30;
    
    public Sprite[] boxSprites; // 아이템 스프라이트

    private List<Item> randomItems; // 랜덤 아이템 3개
    private Grade highestGrade; //최고 아이템 등급

    private void Start()
    {
        DetermineBoxGrade();
    }

    private void Update()
    {
        if (!hasDropped && Vector3.Distance(Player.Instance.transform.position, transform.position) < 2f)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                DropItems();
                hasDropped = true;
            }
        }
    }

    private void DetermineBoxGrade()
    {
        randomItems = LoadItem.Instance.GetRandomUniqueItems(3);

        highestGrade = Grade.Common;
        foreach (Item item in randomItems)
        {
            if (item.grade > highestGrade)
            {
                highestGrade = item.grade;
            }
        }
        SpriteRenderer sr = gameObject.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sprite = boxSprites[(int)highestGrade];
        }
    }

    private void DropItems()
    {
        Animator boxAnim = GetComponent<Animator>();
        if (boxAnim != null)
        {
            boxAnim.SetTrigger(highestGrade.ToString()); // 이때 애니메이션 팡!
        }

        // 3개의 목표 위치 (왼쪽, 중앙, 오른쪽)
        float[] xOffsets = { -1.5f, 0f, 1.5f };

        for (int i = 0; i < randomItems.Count; i++)
        {
            Item item = randomItems[i];
            // 상자 위치에서 생성
            GameObject itemGO = Instantiate(droppedItemPrefab, dropPoint.position, Quaternion.identity);
            
            // 목표 지점 계산
            Vector3 targetPos = dropPoint.position + new Vector3(xOffsets[i], -0.5f, 0); // 바닥으로

            // 점프 코루틴 실행 (포물선)
            StartCoroutine(JumpToPosition(itemGO.transform, targetPos));

            // 초기화
            DroppedItem drop = itemGO.GetComponent<DroppedItem>();
            drop.Initialize(item, this);
            spawnedItems.Add(itemGO);
        }
        
        // 재화 드롭 (얘네는 그냥 튕겨 나가게 둬도 됨)
        SpawnCurrency(goldPrefab, Random.Range(minGold, maxGold + 1));
        SpawnCurrency(gemPrefab, Random.Range(minGem, maxGem + 1));
    }
    
    private void SpawnCurrency(GameObject prefab, int count)
    {
        if (prefab == null) return;

        for (int i = 0; i < count; i++)
        {
            GameObject go = Instantiate(prefab, dropPoint.position, Quaternion.identity);
            
            Rigidbody2D rb = go.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                float randomX = Random.Range(-1f, 1f);
                float randomY = Random.Range(2f, 4f);
                rb.AddForce(new Vector2(randomX, randomY), ForceMode2D.Impulse);
            }
        }
    }

    // [연출] 포물선 점프 이동
    IEnumerator JumpToPosition(Transform item, Vector3 target)
    {
        Vector3 start = item.position;
        float time = 0;
        float duration = 0.5f; // 0.5초 동안 이동

        while (time < 1)
        {
            time += Time.deltaTime / duration;
            
            // 선형 보간 (X, Z 이동)
            Vector3 pos = Vector3.Lerp(start, target, time);
            
            // Y축(높이) 포물선 추가 (sin 그래프 활용)
            pos.y += Mathf.Sin(time * Mathf.PI) * 2f; // 높이 2만큼 점프

            item.position = pos;
            yield return null;
        }
    }

    public void OnItemPicked(GameObject pickedItem)
    {
        foreach (var go in spawnedItems)
        {
            if (go != pickedItem)
                Destroy(go);
        }
        spawnedItems.Clear();
    }
}
