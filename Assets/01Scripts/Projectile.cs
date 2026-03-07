using UnityEngine;

public class Projectile : MonoBehaviour
{
    public ProjectileType pType; // 내 종류

    private Vector2 moveDir;
    private float moveSpeed;
    private float damage;
    private string ownerTag; // 누가 쐈냐 (Player? Enemy?)

    // 매니저가 처음에 타입 설정해줄 때 씀
    public void SetType(ProjectileType type)
    {
        pType = type;
    }

    // 발사될 때마다 초기화
    public void Initialize(Vector2 dir, float speed, float dmg, string tag)
    {
        moveDir = dir;
        moveSpeed = speed;
        damage = dmg;
        ownerTag = tag;
        
        // (선택) 너무 오래 날아가면 자동 반납 (3초 뒤)
        CancelInvoke();
        Invoke("DisableSelf", 3f); 
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            // 오른쪽(양수)이면 false, 왼쪽(음수)이면 true (뒤집기)
            sr.flipY = (dir.x > 0); 
            // (90도 돌려놨으니까 flipX가 아니라 flipY일 수도 있어! 확인 필요)
        }
    }

    private void Update()
    {
        // 쭉 날아가기
        transform.position += (Vector3)(moveDir * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 쏜 주인이면 무시
        if (collision.CompareTag(ownerTag)) return;

        // 적(IDamaged)을 맞췄다면?
        if (collision.TryGetComponent<IDamaged>(out var target))
        {
            target.TakeDamage(damage); // 데미지 줌
            // 2. 🐺 여기가 추가할 부분! 만약 이게 뱀이 쏜 '불'이라면?
            if (pType == ProjectileType.SnakeFire) // 매니저에 등록한 그 타입!
            {
                // 플레이어 스크립트를 가져와서 묘화가 만든 함수 실행!
                // (스크립트 이름이 Player라고 가정할게!)
                if (collision.CompareTag("Player"))
                {
                    Player player = collision.GetComponent<Player>();
                    if (player != null)
                    {
                        // 3초 동안 2씩 데미지를 주는 예시야
                        player.SetBurn(3.0f, 2.0f); 
                    }
                }
            }
            DisableSelf(); // 나 자신은 사라짐(반납)
        }
        // 벽이나 땅에 맞았어도 사라짐
        else if (collision.CompareTag("Ground")) // 태그 확인 필요
        {
            DisableSelf();
        }
    }

    private void DisableSelf()
    {
        // 매니저한테 반납!
        ProjectileManager.Instance.ReturnToPool(this);
    }
}