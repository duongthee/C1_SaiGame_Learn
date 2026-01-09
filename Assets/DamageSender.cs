using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageSender : MonoBehaviour
{
    // Start is called before the first frame update
    protected EnemyController enemyCtrl;

    private void Awake()
    {
        this.enemyCtrl = GetComponent<EnemyController>();
    }

    private void  OnTriggerEnter2D(Collider2D collision) {
        DamageReceiver damageReceiver = collision.GetComponent<DamageReceiver>();
        damageReceiver.Receive(1);

        this.enemyCtrl.despawner.Despawn();
        Debug.Log(collision.name);
    }
}
