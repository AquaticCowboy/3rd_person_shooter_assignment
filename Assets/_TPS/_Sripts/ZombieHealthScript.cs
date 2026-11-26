using UnityEngine;

public class ZombieHealthScript : MonoBehaviour
{

    [Header("Zombie Health Amount")]
    public int zombieHealth = 10;
    [SerializeField] Animator _anim;

    [Header("States")]
    public bool isStunned;
    public bool isDead;
    public bool isStanding;

    private void Awake()
    {
        _anim = GetComponentInChildren<Animator>();
    }

    public void TakeDamage(int _damage, HitZoneArea zone)
    {
        if (isDead) return;
        zombieHealth -= _damage;

        if(zombieHealth > 0)
        {
            switch (zone)
            {
                case HitZoneArea.Head:
                    _anim.SetTrigger("head");
                    break;
                case HitZoneArea.Body:
                    _anim.SetTrigger("body");
                    break;
                case HitZoneArea.Legs:
                    _anim.SetBool("Standing", false);
                    _anim.SetTrigger("leg");
                    break;
            }
        }
        else
        {
            isDead = true;
            _anim.SetTrigger("DeathGround");
        }
    }

}
