using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Shooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.25f;

    private float nextFireTime;

    public Transform turret;

    AudioMaanager audio;

    void Awake(){
        audio = FindObjectOfType<AudioMaanager>();
    }

    void Update()
    {
        if (GameManager.Instance.isGameOver) return;

        if (Mouse.current != null)
        {
          Aim(Mouse.current.position.ReadValue());
        }

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            Aim(Touchscreen.current.primaryTouch.position.ReadValue());
        }

        if (Mouse.current != null && Mouse.current.leftButton.isPressed && Time.time >= nextFireTime)
        {
            Shoot(Mouse.current.position.ReadValue());
            nextFireTime = Time.time + fireRate;
        }

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.isPressed &&
            Time.time >= nextFireTime)
        {
            Shoot(Touchscreen.current.primaryTouch.position.ReadValue());
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot(Vector2 screenPosition)
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPosition);
        worldPos.z = 0f;

        Vector2 dir = worldPos - firePoint.position;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        bullet.GetComponent<Bullet>().SetDirection(dir);
        audio.PlayShootingClip();

        StartCoroutine(Recoil());
    }

    void Aim(Vector2 screenPosition)
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPosition);
         worldPos.z = 0f;

         Vector2 dir = worldPos - turret.position;

         float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        turret.rotation = Quaternion.Euler(0, 0, angle + 90f);
    }

    IEnumerator Recoil()
    {
        Vector3 originalPos = turret.localPosition;

         turret.localPosition -= turret.up * 0.1f;

         yield return new WaitForSeconds(0.05f);

        turret.localPosition = originalPos;
    }
}