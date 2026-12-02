using UnityEngine;
using UnityEngine.InputSystem;

public class ChangeFireTypeGun : MonoBehaviour
{
    //reference pickup script
    PickupDrop pickup;
    private void Start()
    {
        pickup = GetComponent<PickupDrop>();
    }

    //check for input
    public void ChangeWeaponType(InputAction.CallbackContext context)
    {
        GameObject gun = null;
        //check if one of the hands has a gun
        if (pickup.heldItemLeft != null)
        {
            if (pickup.heldItemLeft.name == "Gun") //can be rep[lacedd with a tag later
            {
                //save the weapon
                gun = pickup.heldItemLeft;
            }
        }
        if (pickup.heldItemRight != null)
        { 
            if(pickup.heldItemRight.name == "Gun")
            {
                //Save the waeapon
                gun = pickup.heldItemRight;
            }
        }
        //change the bool of the weapontype
        GunShoot gunScript = gun.GetComponent<GunShoot>();

        gunScript.fullAutoTrue = !gunScript.fullAutoTrue;
    }
}
