using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject Nemico;
    public Transform SpawnPoint;

    private float Intervallo = 3f;
    private float Timer = 0;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Timer = Timer + Time.deltaTime;
        if (Timer >= Intervallo)
        {
            Instantiate(Nemico, SpawnPoint);
            Timer = 0f;
        }
    }
}
