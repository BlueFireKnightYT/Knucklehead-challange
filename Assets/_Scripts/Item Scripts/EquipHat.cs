using UnityEngine;

public class EquipHat : MonoBehaviour, IUsable
{
    public void UseItem(Direction hand, PickupDrop pickup)
    {
        //check if there is a hat
        if (pickup.headItem != null)
        {
            //remove old hat
            GameObject oldHat = pickup.headItem;

            oldHat.GetComponent<Collider>().enabled = true;
            
            Rigidbody oldRb = oldHat.GetComponent<Rigidbody>();
            oldRb.isKinematic = false;
            oldRb.AddForce(new Vector3(Random.Range(-5, 5), Random.Range(0, 5), Random.Range(-5, 5)), ForceMode.Impulse);

            oldHat.transform.parent = null;
            
            pickup.headItem = null;
        }
        
        //equips new hat

        if (hand == Direction.Left)
        {
            pickup.heldItemLeft = null;
            pickup.hasItemLeft = false;
        }
        else
        {
            pickup.heldItemRight = null;
            pickup.hasItemRight = false;
        }
        transform.parent = pickup.gameObject.transform;

        transform.position = pickup.hatPos.position;
        transform.rotation = Quaternion.identity;
            
        pickup.headItem = this.gameObject;
    }
}
