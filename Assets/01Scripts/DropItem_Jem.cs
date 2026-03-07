using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public enum CurrencyType { Gold, Gem } // 종류 구분용
[RequireComponent(typeof(CircleCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class DropItem_Jem : MonoBehaviour, IPickuped
{
    public CurrencyType type; // 에디터에서 설정 (골드는 Gold, 마석은 Gem)
    public int amount = 10;   // 얼마 줄지
    
    public delegate void PickupJam();
    public static event PickupJam OnPickupJam;

    CircleCollider2D col;
    Rigidbody2D rig;

    private bool isSetTarget = false;
    private GameObject target;
    private float pickupTimePer;

    private void Start()
    {
        // 2초 뒤 자동 자석
        Invoke("AutoMagnet", 2f);
    }
    
    private void AutoMagnet()
    {
        OnPickUp(Player.Instance.gameObject);
    }

    private void Awake()
    {
        if (TryGetComponent<CircleCollider2D>(out col))
        {
            col.radius = 0.2f;
            //col.isTrigger = true;
        }
        if (TryGetComponent<Rigidbody2D>(out rig))
        {
            rig.gravityScale = 1.0f;

            Vector2 initVelocity = Vector2.zero;
            initVelocity.x = Random.Range(-0.5f, 0.5f);
            initVelocity.y = Random.Range(2.0f, 2.0f);
            rig.AddForce(initVelocity, ForceMode2D.Impulse);
        }
    }

    private void Update()
    {
        if (isSetTarget && target.activeSelf)
        {
            pickupTimePer += Time.deltaTime;
            transform.position = Vector3.Lerp(transform.position, target.transform.position, pickupTimePer / 2f);
            
            // 플레이어와 닿으면 획득!
            if (Vector3.Distance(transform.position, target.transform.position) < 0.5f)
            {
                GetReward(); // 보상 획득 함수 호출
                Destroy(gameObject);
            }
        }
    }
    
    private void GetReward()
    {
        if (type == CurrencyType.Gold)
        {
            Player.Instance.ResourseManager.ChangeMoney(amount);
            Debug.Log($"골드 획득: {amount}");
        }
        else if (type == CurrencyType.Gem)
        {
            Player.Instance.ResourseManager.ChangeGem(amount);
            Debug.Log($"마석 획득: {amount}");
        }
    }

    public void OnPickUp(GameObject picker)
    {
        rig.gravityScale = 0f;
        rig.velocity = Vector3.zero;
        isSetTarget = true;
        target = picker;
        pickupTimePer = 0f;
    }
}
