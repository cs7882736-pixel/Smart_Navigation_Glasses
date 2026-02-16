using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnBall : MonoBehaviour
{
    public GameObject prefab; // 記得在 Inspector 拖入球體 Prefab
    public float spawnSpeed = 5f;

    void Update()
    {
        // 偵測右手食指扳機鍵
        if (OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger))
        {
            if (prefab != null)
            {
                GameObject spawnedBall = Instantiate(prefab, transform.position, transform.rotation);
                Rigidbody spawnedBallRB = spawnedBall.GetComponent<Rigidbody>();

                if (spawnedBallRB != null)
                {
                    spawnedBallRB.velocity = transform.forward * spawnSpeed;
                }
            }
        }
    }
}