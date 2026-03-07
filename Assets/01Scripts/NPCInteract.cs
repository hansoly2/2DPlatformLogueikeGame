using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCInteract : MonoBehaviour
{
    [SerializeField] private float interactionRange = 3f;
    private Player _player;

    private void Awake()
    {
        // 자기 자신의 Player 컴포넌트를 미리 찾아둡니다.
        _player = GetComponent<Player>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F)) // 상호작용 키
        {
            // 자신의 위치를 기준으로 주변을 탐색합니다.
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactionRange);

            foreach (var hit in hits)
            {
                // 찾은 대상이 INPCInteractable 인터페이스를 가지고 있는지 확인합니다.
                INPCInteractable interactable = hit.GetComponent<INPCInteractable>();
                if (interactable != null)
                {
                    // 인터페이스를 가지고 있다면, Interact 메서드를 호출하면서
                    // 자기 자신의 Player 정보를 넘겨줍니다.
                    interactable.Interact(_player);
                    
                    // 가장 가까운 대상 하나와만 상호작용하고 싶다면 break;
                    break; 
                }
            }
        }
    }
}