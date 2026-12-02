using System.Collections;
using UnityEngine;

public class GunShoot : MonoBehaviour, IUsable, IStopUsable
{
    PoolSystem poolSystem;

    [Header("Ammo")]
    public int maxAmmo;
    public int ammo;

    [Header("fire options")]
    [SerializeField] float fireRate;

    [Header("FireType")]
    public bool fullAutoTrue;

    [Header("Objects")]
    [SerializeField] private Transform shootPoint;
    [SerializeField] private GameObject bulletPrefab;

    //for shoot cooldown
    bool canShoot = true;

    //for coroutine
    bool isShooting;

    //for ammo checks and such
    bool readyToShoot = true;
    bool timerRunning;
    float timerTarget;

    Coroutine shootingCoroutine;
    private void Start()
    {
        poolSystem = PoolSystem.poolSystem;
    }
    private void Update()
    {
        if(!readyToShoot)
        {
            if(!timerRunning && !fullAutoTrue)
            {
                timerTarget = Time.time + fireRate;
                timerRunning = true;
            }

            if(timerRunning && Time.time > timerTarget && !fullAutoTrue)
            {
                readyToShoot = true;
                timerRunning = false;
            }
        }

        if (ammo <= 0)
        {
            canShoot = false;
        }
        else
            canShoot = true;
    }
    public void UseItem(Direction hand, PickupDrop pickupScript)
    {
        //check if it has ammo
        if (ammo > 0)
        {
            //checks if its in full auto mode or single mode
            //if full auto:
            if (fullAutoTrue)
            {
                if(canShoot && readyToShoot)
                {
                    //start coroutine which shoots untill shooting bool turns false
                    shootingCoroutine = StartCoroutine(FullAutoShoot());
                    readyToShoot = false;
                }
            }
            //if single shot:
            else
            {
                //if can shoot
                //shoot
                if (canShoot && readyToShoot)
                {
                    Shoot();
                    readyToShoot = false;
                }
            }
        }
    }

    public void StopItem(Direction hand, PickupDrop pickupScript)
    {
        //checks if coroutine is running
        if(isShooting)
        {
            //stops coroutine
            isShooting = false;
            StopCoroutine(shootingCoroutine);
        }
    }

    void Shoot()
    {
        ammo--;
        //get bullet from pool
        GameObject bullet = poolSystem.FindObject(bulletPrefab);

        //set position of bullet to shootpoint
        bullet.transform.position = shootPoint.position;
        //set rotation to guns rotation 
        bullet.transform.rotation = shootPoint.rotation;
        //enable bullet
        bullet.SetActive(true);
        bullet.GetComponent<Bullet>().Shoot();
    }

    IEnumerator FullAutoShoot()
    {
        isShooting = true;
        while(isShooting)
        {
            if (ammo > 0)
            {
                Shoot();
                yield return new WaitForSeconds(fireRate);
            }
            else break;
                
        }
        readyToShoot = true;
    }
}
