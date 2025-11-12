using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPush : MonoBehaviour
{
    [SerializeField]
    private float pushPower;

    private void OnControllerColliderHit(ControllerColliderHit WhatWehit)
    {
        Rigidbody rigg = WhatWehit.collider.attachedRigidbody;
        if (rigg != null)
        {
            Vector3 forceDirection = WhatWehit.transform.position - transform.position;
            forceDirection.y = 0;
            forceDirection.Normalize();

            rigg.AddForceAtPosition(forceDirection * pushPower, transform.position, ForceMode.Impulse);
            gameObject.GetComponent<ConstantForce>().torque = new Vector3(0, 10, 0);
            StartCoroutine(ResetTorque());
        }

    }
    IEnumerator ResetTorque()
    {
        yield return new WaitForSeconds(0.5f);
        gameObject.GetComponent<ConstantForce>().torque = Vector3.zero;
    }
}
