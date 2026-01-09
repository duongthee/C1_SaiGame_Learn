using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCtrl : MonoBehaviour
{
    // Start is called before the first frame update
    public DamageReceiver damageReceiver;

    private void Awake ()
    {
        this.damageReceiver = GetComponent<DamageReceiver>();
    }
}
