using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace VN{
public class UIManager : MonoBehaviour
{

    public PlayerInventory playerInventory; 

    EquipmentWindowUI equipmentWindowUI;

    [Header("UI window")]
    public GameObject weaponInventoryWindow;  
    public GameObject selectWindow;
    public GameObject hudWindow;
    [Header("Weapon Slot Inventory")]
    public GameObject weaponInventorySlotPrefab;

    public Transform weaponInventorySlotsParent; 

    
    WeaponInventorySlot[] weaponInventorySlots;


    private void Awake() {
        equipmentWindowUI = FindObjectOfType<EquipmentWindowUI>();
    }

    private void Start() {
        weaponInventorySlots = weaponInventorySlotsParent.GetComponentsInChildren<WeaponInventorySlot>(true);
        equipmentWindowUI.LoadWeaponsOnEquipmentScreen(playerInventory);
    }

    public void UpdateUI()
    {
        #region Weapon Inventory Slots

        for (int i = 0; i < weaponInventorySlots.Length; i++)
        {
            if(i < playerInventory.weaponsInventory.Count)
            {
                if(weaponInventorySlots.Length < playerInventory.weaponsInventory.Count)
                {
                    Instantiate(weaponInventorySlotPrefab, weaponInventorySlotsParent);
                    weaponInventorySlots = weaponInventorySlotsParent.GetComponentsInChildren<WeaponInventorySlot>(true);
                }
                weaponInventorySlots[i].AddItem(playerInventory.weaponsInventory[i]);
            }
            else{
                weaponInventorySlots[i].ClearInventorySlot();
            }
        }


        #endregion
    }



    public void OpenSelectWindow()
    {
        selectWindow.SetActive(true);
    }


    public void CloseSelectWindow()
    {
        selectWindow.SetActive(false);
    }


    public void CloseAllInventoryWindow()
    {
        weaponInventoryWindow.SetActive(false);
    }
}
}