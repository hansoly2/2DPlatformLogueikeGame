using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Portal : MonoBehaviour, INPCInteractable
{
    private bool isPortalOpen = false;

    private SpriteRenderer sr;
    private BoxCollider2D col;
    
    public InteractType GetInteractType() => InteractType.Portal;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();
        closePortal();
    }

    public void openPortal()
    {
        isPortalOpen = true;
    }

    private void closePortal()
    {
        isPortalOpen = false;
        
    }

    public void Interact(Player player)
    {
        if (isPortalOpen)
        {
            Debug.Log("포탈입장");
            StageManager stageManager = FindObjectOfType<StageManager>();
            if (stageManager != null)
            {
                stageManager.GoToNextStage();
            }
        }
    }
}
