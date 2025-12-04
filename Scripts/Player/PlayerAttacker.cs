using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VN{
public class PlayerAttacker : MonoBehaviour
{

    WeapanSlotManager weaponSlotManager;
    AnimatorHandler animatorHandler;

    InputHandler inputHandler;

    public string lastAttack;

    private void Awake() {
        animatorHandler = GetComponentInChildren<AnimatorHandler>();
        weaponSlotManager = GetComponentInChildren<WeapanSlotManager>();
        inputHandler = GetComponent<InputHandler>();
    }


    public void HandleWeaponCombo(WeaponItem weapon)
    {
        if(inputHandler.comboFlag)
        {
            animatorHandler.anim.SetBool("canDoCombo", false);
            if(lastAttack == weapon.OH_Light_Attack_1)
            {
                animatorHandler.PlayTargetAnimation(weapon.OH_Light_Attack_2,true);
            }
        }
        
    }


    public void HandleLightAttack01(WeaponItem weapon)
    {
        weaponSlotManager.attackingWeapon = weapon;
        animatorHandler.PlayTargetAnimation(weapon.OH_Light_Attack_1,true);
        lastAttack = weapon.OH_Light_Attack_1;
    }

    public void HandleLightAttack02(WeaponItem weapon)
    {
        weaponSlotManager.attackingWeapon = weapon;
        animatorHandler.PlayTargetAnimation(weapon.OH_Light_Attack_2,true);
        lastAttack = weapon.OH_Light_Attack_2;
    }

    public void HandleHeavyAttack01(WeaponItem weapon)
    {
        animatorHandler.PlayTargetAnimation(weapon.OH_Heavy_Attack_1,true);
        lastAttack = weapon.OH_Heavy_Attack_2;
    }

    public void HandleHeavyAttack02(WeaponItem weapon)
    {
        animatorHandler.PlayTargetAnimation(weapon.OH_Heavy_Attack_2,true);
        lastAttack = weapon.OH_Heavy_Attack_2;
    }
}
}