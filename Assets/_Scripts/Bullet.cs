using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class Bullet : MonoBehaviour
{
    PoolSystem poolSystem;
    [SerializeField] float despawntime;
    [SerializeField] float shootForce;

    Rigidbody rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        poolSystem = PoolSystem.poolSystem;
    }
    public void Shoot()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        //add force to the rigidbody in impuklse nmode so it shoots
        rb.AddForce(transform.forward * shootForce, ForceMode.Impulse);
        StartCoroutine(despawnBullet());
    }

    private void OnCollisionEnter(Collision collision)
    {
        ReturnToPool();
    }

    public IEnumerator despawnBullet()
    {
        yield return new WaitForSeconds(despawntime);
        ReturnToPool();
    }

    void ReturnToPool()
    {
        poolSystem.ReturnToPool(gameObject);
    }
}
