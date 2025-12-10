using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyProximityShooter : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float detectionRange = 15f;
    public float fireCooldown = 1.2f;
    public int ammo = 30;
    public string playerTag = "Player";

    private Transform player;
    private float timer;

    private void Start()
    {
        var p = GameObject.FindGameObjectWithTag(playerTag);
        if (p != null) player = p.transform;
    }

    private void Update()
    {
        if (player == null) return;

        timer -= Time.deltaTime;

        if (timer <= 0 && ammo != 0 &&
            Vector3.Distance(transform.position, player.position) <= detectionRange)
        {
            Shoot();
            timer = fireCooldown;
        }
    }

    private void Shoot()
    {
        if (ammo > 0) ammo--;

        transform.LookAt(player);

        Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
    }
}
