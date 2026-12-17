using UnityEngine;

[System.Serializable]
public class WeaponData
{
    public string weaponName = "M14";
    public int magazineSize = 30;
    public int reserveAmmo = 120;
    public int damage = 25;
    public float range = 100f;
    public float fireDelay = 0.15f;
}

public class WeaponSystem : MonoBehaviour
{
    [Header("References")]
    public Camera fpsCamera;
    public ParticleSystem muzzleFlash;
    public GameObject hitEffectPrefab;
    public LayerMask hitMask = ~0;

    [Header("Weapons: 0=M14, 1=AWM, 2=M1887")]
    public WeaponData[] weapons = new WeaponData[3];
    int selectedWeapon;
    int ammoInMagazine;
    float nextFireTime;
    bool reloading;

    WeaponData Current => weapons[selectedWeapon];

    void Start()
    {
        if (!fpsCamera) fpsCamera = Camera.main;
        if (weapons == null || weapons.Length < 3)
        {
            weapons = new WeaponData[] {
                new WeaponData { weaponName="M14", magazineSize=30, reserveAmmo=120, damage=25, range=100, fireDelay=.15f },
                new WeaponData { weaponName="AWM", magazineSize=5, reserveAmmo=30, damage=100, range=250, fireDelay=1f },
                new WeaponData { weaponName="M1887", magazineSize=2, reserveAmmo=24, damage=18, range=22, fireDelay=.7f }
            };
        }
        ammoInMagazine = Current.magazineSize;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectWeapon(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelectWeapon(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SelectWeapon(2);
        if (Input.GetKeyDown(KeyCode.R)) StartCoroutine(Reload());
        if (Input.GetMouseButton(0)) Fire();
    }

    void SelectWeapon(int index)
    {
        if (index < 0 || index >= weapons.Length || index == selectedWeapon) return;
        selectedWeapon = index;
        ammoInMagazine = Current.magazineSize;
        reloading = false;
    }

    void Fire()
    {
        if (reloading || Time.time < nextFireTime) return;
        if (ammoInMagazine <= 0) return;
        nextFireTime = Time.time + Current.fireDelay;
        ammoInMagazine--;
        if (muzzleFlash) muzzleFlash.Play();

        if (!fpsCamera) return;
        Ray ray = new Ray(fpsCamera.transform.position, fpsCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, Current.range, hitMask))
        {
            EnemyAI enemy = hit.collider.GetComponentInParent<EnemyAI>();
            if (enemy) enemy.TakeDamage(Current.damage);
            if (hitEffectPrefab) Instantiate(hitEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
        }
    }

    System.Collections.IEnumerator Reload()
    {
        if (reloading || ammoInMagazine >= Current.magazineSize || Current.reserveAmmo <= 0) yield break;
        reloading = true;
        yield return new WaitForSeconds(1.5f);
        int needed = Current.magazineSize - ammoInMagazine;
        int loaded = Mathf.Min(needed, Current.reserveAmmo);
        ammoInMagazine += loaded;
        Current.reserveAmmo -= loaded;
        reloading = false;
    }

    void OnGUI()
    {
        GUI.color = Color.white;
        GUI.Label(new Rect(Screen.width - 220, 20, 200, 28), Current.weaponName);
        GUI.Label(new Rect(Screen.width - 220, 48, 200, 28), ammoInMagazine + " / " + Current.reserveAmmo);
        GUI.Label(new Rect(Screen.width / 2 - 8, Screen.height / 2 - 14, 30, 30), "+");
    }
}
