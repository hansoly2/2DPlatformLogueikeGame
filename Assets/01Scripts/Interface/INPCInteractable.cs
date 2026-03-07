using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum InteractType { Buy, PickUp, Upgrade, Reroll, Portal}
public interface INPCInteractable
{
    void Interact(Player player); 
    InteractType GetInteractType(); // 어떤 종류의 상호작용인지 알려줘!
}
