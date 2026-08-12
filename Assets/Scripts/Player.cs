using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class Player : NetworkBehaviour
{
    [SerializeField] public float speed = 5.0f;
    public ObjectPooler bulletPool;

    void Start() {
        if (!IsOwner)
        {
            var rb = GetComponent<Rigidbody2D>();
            rb.isKinematic = true;
        }
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            transform.position = GetSafeSpawnPosition();
        }
    }

    private Vector3 GetSafeSpawnPosition()
    {
        return new Vector3(Random.Range(-5f, 5f), -4f, 0f);
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            this.transform.position += Vector3.left * this.speed * Time.deltaTime;
        } 
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            this.transform.position += Vector3.right * this.speed * Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.F) || Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    // private void Move()
    // {
    // }

    private void Shoot()
    {
        GameObject bullet = bulletPool.GetPooledObject();
        bullet.transform.position = transform.position;
        bullet.SetActive(true);

        Rigidbody2D rgBody = bullet.GetComponent<Rigidbody2D>();
        if (rgBody != null)
        {
            rgBody.velocity = Vector2.up * speed;
        }
        gameObject.GetComponent<AudioSource>().Play();
    }
}
