using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    [SerializeField] GameObject Bullet;
    [SerializeField] Transform Nemico;

    private float BulletRateo = 1f;
    float FireRate = 5;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time >= BulletRateo)
        {
            Instantiate(Bullet, transform.position, Quaternion.identity);
            BulletRateo = Time.time + FireRate;
        }



    }
}
