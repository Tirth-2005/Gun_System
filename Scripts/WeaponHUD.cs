using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponHUD : MonoBehaviour
{
    private WeaponManager weaponManager;

    // Start is called before the first frame update
    void Start()
    {
        weaponManager = GetComponent<WeaponManager>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void UpdateHUD()
    {
        Gun currentWeapon = weaponManager.GetCurrentWeapon();

        if (currentWeapon == null) return;

        Debug.Log($"[HUD] Weapon: {currentWeapon.name} | Ammo: {currentWeapon.currentAmmo}/{currentWeapon.maxAmmo}");
    }
}
