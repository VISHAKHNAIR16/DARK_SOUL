using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace VN{
public class WeaponInventorySlot : MonoBehaviour
{
    public Image icon;
    WeaponItem item;

    public void AddItem(WeaponItem newItem)
    {
        item = newItem;
        icon.sprite = item.itemIcon;
        gameObject.SetActive(true);
        icon.enabled = true;
    }    

    public void ClearInventorySlot()
    {
        item = null;
        icon.sprite = null;
        gameObject.SetActive(false);
        icon.enabled=false;
    }
}
}