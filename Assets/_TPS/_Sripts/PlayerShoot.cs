using System.Xml;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.UIElements;

[System.Serializable]
public class WeaponSlot
{
    public GameObject weaponModel;
    public Transform leftHandIK;
}

public class PlayerShoot : MonoBehaviour
{
    TPS_InputActions tpsInput;
    PlayerMove playerMove;
    Animator _anim;

    [Header("Weapon Switching")]
    public WeaponSlot[] _weapons;
    public RigBuilder rigBuilder;
    public TwoBoneIKConstraint leftHandConstraint;
    public Rig rig;
    public MultiAimConstraint bodyAim;
    public Vector3 pistolOffset;
    public Vector3 longGunOffset;


    [Header("Set Weapon Type")]
    public int weaponID = 0;

    [Header("HUD Elements")]
    public GameObject aimPanel;
    public GameObject scopePanel;
    public Image crosshair;
    public Sprite pistolCrosshair;
    public Sprite shotgunCrosshair;

    [Header("Projectile Effects")]
    public Rigidbody bulletTrail;
    public GameObject bulletHoleDecal;
    public GameObject bulletImpactEffect;
    

    [Header("Spawn Points")]
    public Transform gunSpawn;
    public Transform pistolSpawn;
    public Transform rifleSpawn;
    public Transform shotgunSpawn;
    public Transform aimDebugObject;

    [Header("Damage")]
    // Pistol Damage
    public int pistolHeadDamage = 30;
    public int pistolBodyDamage = 10;
    public int pistolLegDamage = 10;

    //Shotgun Damage
    public int shotHeadDamage = 60;
    public int shotBodyDamage = 20;
    public int shotLegDamage = 20;

    //Rifle Damage
    public int rifleHeadDamage = 30;
    public int rifleBodyDamage = 10;
    public int rifleLegDamage = 10;

    [Header("Layer Masks")]
    public LayerMask aimCollisionMask = new LayerMask();
    public LayerMask enviroment = new LayerMask();

    [Header("Ray Distance")]
    public float pistolDistance = 100;
    public float shotDistance = 15;
    public float rifleDistance = 999;

    [Header("Weapon Speed")]
    public float pistolSpeed = 0.25f;
    public float shotSpeed = 1f;
    public float rifleSpeed = 1f;
    [SerializeField] private float gunCoolDown;

    [Header("Shot Amount")]
    public int shotAmount = 7;
    public float randomAccuracy = 5;

    private void Awake()
    {
        tpsInput = new TPS_InputActions();
        playerMove = GetComponent<PlayerMove>();
        _anim = GetComponent<Animator>();

        EquipWeapon(weaponID);
    }

    private void OnEnable() => tpsInput.Enable();

    private void OnDisable() => tpsInput.Disable();

    private void Update()
    {
        aimPanel.SetActive(playerMove.isAiming ? true : false);
        scopePanel.SetActive(playerMove.isAiming && playerMove.isScoped ? true : false);
        rig.weight = playerMove.isAiming ? 1 : 0;
        
        
        if (gunCoolDown > 0) gunCoolDown -= Time.deltaTime;
        else gunCoolDown = 0;

        if (tpsInput.Player.Weapon1.triggered) {
            weaponID = 0;
            EquipWeapon(weaponID);
        }
        if (tpsInput.Player.Weapon2.triggered)
        {
            weaponID = 1;
            EquipWeapon(weaponID);
        }
        if (tpsInput.Player.Weapon3.triggered)
        {
            weaponID = 2;
            EquipWeapon(weaponID);
        }

        Vector2 ScreenCenterPoint = new Vector2(Screen.width / 2, Screen.height / 2);
        Ray ray = Camera.main.ScreenPointToRay(ScreenCenterPoint);

        if (tpsInput.Player.Shoot.triggered && playerMove.isAiming && gunCoolDown <= 0)
        {
            switch (weaponID)
            {
                case 0:
                    gunCoolDown = pistolSpeed;
                    FirePistol();
                    break;
                case 1:
                    gunCoolDown = rifleSpeed;
                    FireRifle();
                    break;
                case 2:
                    gunCoolDown = shotSpeed;
                    FireShotgun();
                    break;
            }
        }

        if (Physics.Raycast(ray, out RaycastHit rayCastHit, 999f, aimCollisionMask))
        {
            aimDebugObject.position = rayCastHit.point;
            gunSpawn.LookAt(rayCastHit.point);
            pistolSpawn.LookAt(rayCastHit.point);
            rifleSpawn.LookAt(rayCastHit.point);
            shotgunSpawn.LookAt(rayCastHit.point);
        }
    }

    void EquipWeapon(int id)
    {
        for(int i = 0; i < _weapons.Length; i++)
        {
            _weapons[i].weaponModel.SetActive(i == id);
        }
        var slot = _weapons[id];
        var data = leftHandConstraint.data;
        data.target = slot.leftHandIK;
        leftHandConstraint.data = data;

        rigBuilder.Build();
    }

    void FirePistol()
    {
        MusicManager.Instance.PlayMusic("PistolFire", 0);
        _anim.SetTrigger("Pistol");
        Rigidbody _trail;
        _trail = Instantiate(bulletTrail, pistolSpawn.position, pistolSpawn.rotation) as Rigidbody;
        _trail.AddForce(pistolSpawn.forward * 300, ForceMode.Impulse);
        if(Physics.Raycast(pistolSpawn.position, pistolSpawn.forward, 
            out RaycastHit hit, pistolDistance))
        {
            WeaponHit(hit, pistolHeadDamage, pistolBodyDamage, pistolHeadDamage);
        }
    }

    void FireRifle()
    {
        MusicManager.Instance.PlayMusic("RifleFire", 0);
        Rigidbody _trail;
        _trail = Instantiate(bulletTrail, rifleSpawn.position, rifleSpawn.rotation) as Rigidbody;
        _trail.AddForce(rifleSpawn.forward * 300, ForceMode.Impulse);
        if (Physics.Raycast(rifleSpawn.position, rifleSpawn.forward,
            out RaycastHit hit, pistolDistance))
        {
            WeaponHit(hit, rifleHeadDamage, rifleBodyDamage, rifleLegDamage);
        }
    }
    void FireShotgun()
    {
        MusicManager.Instance.PlayMusic("ShotgunFire", 0);
        for(int i = 0; i < shotAmount; i++)
        {
            Rigidbody _trail;
            Vector3 shotAngle = GetShotgunDirection();
            _trail = Instantiate(bulletTrail, shotgunSpawn.position, shotgunSpawn.rotation) as Rigidbody;
            _trail.AddForce(shotAngle * 300, ForceMode.Impulse);
            if (Physics.Raycast(shotgunSpawn.position, shotAngle,
                out RaycastHit hit, pistolDistance))
            {
                WeaponHit(hit, shotHeadDamage, shotBodyDamage, shotLegDamage);
            }
        }

    }

    Vector3 GetShotgunDirection()
    {
        Vector3 targetPos = shotgunSpawn.position + shotgunSpawn.forward * 30;

        targetPos = new Vector3(targetPos.x + Random.Range(-randomAccuracy, randomAccuracy), 
                                targetPos.y + Random.Range(-randomAccuracy, randomAccuracy),
                                targetPos.z + Random.Range(-randomAccuracy, randomAccuracy));

        Vector3 _direction = targetPos - shotgunSpawn.position;
        return _direction.normalized;
    }

    void WeaponHit(RaycastHit hit, int headDamage, int bodyDamage, int legDamage)
    {
        Debug.Log("you hit " + hit.collider.name );
        
        if((enviroment.value & (1 << hit.collider.gameObject.layer)) != 0)
        {
            Instantiate(bulletHoleDecal, hit.point, Quaternion.LookRotation(hit.normal));
            Instantiate(bulletImpactEffect, hit.point, Quaternion.LookRotation(hit.normal));
        }

        if(hit.collider.tag == "Enemy")
        {
            ZombieHitZone zone = hit.collider.GetComponent<ZombieHitZone>();
            if(zone != null)
            {
                zone.ZombieShoot(headDamage, bodyDamage, legDamage);
            }
        }
    }
    private void LateUpdate()
    {
        Vector3 _offset = bodyAim.data.offset;
        if (playerMove.isAiming)
        {
            if (weaponID == 0)
            {
                _offset = pistolOffset;
            }
            else
                _offset = longGunOffset;
        }

        bodyAim.data.offset = _offset;

    }

}
