using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 투사체 종류 (나중에 더 추가하면 됨)
public enum ProjectileType
{
    EnemyBullet,  // 적 투사체
    SnakeFire
}

// 묘화가 만든 Singleton<T> 상속받기!
public class ProjectileManager : Singleton<ProjectileManager>
{
    [Header("Prefabs")]
    // 에디터에서 순서대로 프리팹 넣어줘야 함 (Enum 순서랑 같게!)
    public GameObject[] projectilePrefabs; 

    // 종류별로 줄 세워두는 창고 (큐 배열)
    private Queue<Projectile>[] pools;
    private int initPoolSize = 20; // 처음에 20개씩 만들어둠

    private void Awake()
    {
        // 싱글톤 초기화는 Singleton<T>에서 해주니까 생략 가능하지만,
        // 풀 초기화는 여기서 해야 함.
        InitPool();
    }

    private void InitPool()
    {
        pools = new Queue<Projectile>[projectilePrefabs.Length];

        for (int i = 0; i < projectilePrefabs.Length; i++)
        {
            pools[i] = new Queue<Projectile>();
            
            // 미리 20개씩 생성해서 꺼둠
            for (int j = 0; j < initPoolSize; j++)
            {
                CreateNewProjectile((ProjectileType)i);
            }
        }
    }

    // 새거 만들어서 큐에 넣는 함수
    private Projectile CreateNewProjectile(ProjectileType type)
    {
        GameObject obj = Instantiate(projectilePrefabs[(int)type], transform);
        Projectile proj = obj.GetComponent<Projectile>();
        
        // 타입 정보 심어주기 (나중에 반납할 때 필요)
        proj.SetType(type); 
        
        obj.SetActive(false);
        pools[(int)type].Enqueue(proj);
        return proj;
    }

    // [외부에서 호출] 야! 총알 하나 줘!
    public void Fire(ProjectileType type, Vector3 pos, Vector2 dir, float speed, float damage, string ownerTag)
    {
        Projectile proj = null;

        // 1. 창고에 남은 거 있나?
        if (pools[(int)type].Count > 0)
        {
            proj = pools[(int)type].Dequeue();
        }
        else
        {
            // 2. 없으면 새로 만듦
            proj = CreateNewProjectile(type);
        }

        // 3. 위치 잡고 발사!
        proj.transform.position = pos;
        proj.gameObject.SetActive(true);
        proj.Initialize(dir, speed, damage, ownerTag);
    }

    // [반납] 다 썼어요~
    public void ReturnToPool(Projectile proj)
    {
        proj.gameObject.SetActive(false);
        pools[(int)proj.pType].Enqueue(proj); // 제자리에 반납
    }
}