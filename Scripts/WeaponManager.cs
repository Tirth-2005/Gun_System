using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public Gun primarySlot1;
    public Gun primarySlot2;
    public Gun secondarySlot;

    private Gun currentWeapon;

    void Start()
    {
        if (primarySlot1 != null) primarySlot1.gameObject.SetActive(false);
        if (primarySlot2 != null) primarySlot2.gameObject.SetActive(false);
        if (secondarySlot != null) secondarySlot.gameObject.SetActive(false);

        EquipWeapon(primarySlot1);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            EquipWeapon(primarySlot1);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            EquipWeapon(primarySlot2);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            EquipWeapon(secondarySlot);
    }

    void EquipWeapon(Gun weapon)
    {
        if (weapon == null)
            return;
        
        if (currentWeapon != null)
            currentWeapon.gameObject.SetActive(false);

        currentWeapon = weapon;
        currentWeapon.gameObject.SetActive(true);

        Debug.Log(""+ currentWeapon.name + "("+ currentWeapon.weaponType + ")");

    }

    public Gun GetCurrentWeapon()
    {
        return currentWeapon;
    }
}
