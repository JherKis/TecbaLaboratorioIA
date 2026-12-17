using UnityEngine;

public class GrenadeThrower : MonoBehaviour
{
    public Camera fpsCamera;
    public GameObject grenadePrefab;
    public float throwForce = 14f;
    public int grenades = 3;

    void Start() { if (!fpsCamera) fpsCamera = Camera.main; }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G)) ThrowGrenade();
    }

    void ThrowGrenade()
    {
        if (grenades <= 0 || !grenadePrefab || !fpsCamera) return;
        grenades--;
        GameObject grenade = Instantiate(grenadePrefab, fpsCamera.transform.position + fpsCamera.transform.forward, Quaternion.identity);
        Rigidbody rb = grenade.GetComponent<Rigidbody>();
        if (!rb) rb = grenade.AddComponent<Rigidbody>();
        rb.AddForce(fpsCamera.transform.forward * throwForce + Vector3.up * 3f, ForceMode.VelocityChange);
        GrenadeExplosion explosion = grenade.GetComponent<GrenadeExplosion>();
        if (!explosion) explosion = grenade.AddComponent<GrenadeExplosion>();
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, Screen.height - 55, 180, 25), "Granadas: " + grenades);
    }
}
