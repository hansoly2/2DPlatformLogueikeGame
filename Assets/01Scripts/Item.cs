using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Grade { Common, Rare, Unique, Legendary }

[System.Serializable]
public class Item
{
    public int id;
    public string name;
    public Grade grade;
    public float hp;
    public float attack;
    public float attackSpeed;
    public float moveSpeed;
    public float cooldownReduction;
    public string effect;
    public string[] traits;
}
