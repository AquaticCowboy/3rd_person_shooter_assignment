using System;
using UnityEngine;

public enum HitZoneArea{ Body, Head, Legs }

public class ZombieHitZone : MonoBehaviour
{
    public HitZoneArea area = HitZoneArea.Body;
    [SerializeField] public ZombieHealthScript healthScript;

    public void ZombieShoot(int headDamage, int bodyDamage, int legDamage)
    {
        int damage = 0;
        
        switch (area)
        {
            case HitZoneArea.Head:
                damage = headDamage;
                break;
            case HitZoneArea.Body:
                damage = bodyDamage;
                    break;
            case HitZoneArea.Legs:
                damage = legDamage;
                    break;
        }
        healthScript.TakeDamage(damage, area);

    }


}
