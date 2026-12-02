using UnityEngine;

public class AmmoClip : MonoBehaviour, IUsable
{
    public void UseItem(Direction hand, PickupDrop pickupScript)
    {
        bool hasGun = false;
        GameObject gun = null;
        //checks other hand for gun
        if(hand == Direction.Left)
        {
            if (pickupScript.heldItemRight.name == "Gun")
            {
                hasGun = true;
                gun = pickupScript.heldItemRight;
            }
        }
        else 
        {
            if (pickupScript.heldItemLeft.name == "Gun")
            {
                hasGun = true;
                gun = pickupScript.heldItemLeft;
            }
        }

        //check if gun is found
        if(hasGun)
        {
            //get gun script
            GunShoot gunScript = gun.GetComponent<GunShoot>();
            //refill ammo
            gunScript.ammo = gunScript.maxAmmo;
            //destroy object
            Destroy(this.gameObject); //can be replaced with pool later :)
        }
    }
}
