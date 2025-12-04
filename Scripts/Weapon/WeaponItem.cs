using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName= "Items/Weapon Item")]
public class WeaponItem : Item
{
    public GameObject modelPrefab;
    public bool isUnarmed;
    
    [Header("Idle Animation")]
    public string Right_Arm_Idle_01;
    public string Left_Arm_Idle_01;


    [Header("Stamina Costs")]
    public int baseStamina;
    public float lightAttackMultiplier;

    public float heavyAttackMultiplier;



    [Header("Attack Animation")]
    public string OH_Light_Attack_1;
    public string OH_Light_Attack_2;
    public string OH_Heavy_Attack_1;
    public string OH_Heavy_Attack_2;
}
