using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;

public class UseHeldObjects : MonoBehaviour
{
    //reference interface
    IUsable useInterface;
    IStopUsable stopInterface;
    //reference pickup script
    PickupDrop pickup;
    Direction hand;
    private void Start()
    {
        //get the pickup script
        pickup = GetComponent<PickupDrop>();
    }

    public void Left(InputAction.CallbackContext context)
    {
        //get left held object from pickup script
        GameObject heldLeft = pickup.heldItemLeft;
        hand = Direction.Left;

        if(context.performed)
        {
            //call useobject
            UseObject(heldLeft);
        }

        if (context.canceled)
        {
            //call stopobject
            StopObject(heldLeft);
        }
    }

    public void Right(InputAction.CallbackContext context)
    {
        GameObject heldRight = pickup.heldItemRight;
        hand = Direction.Right;

        //Get  right held object from pickup script
        if (context.performed)
        {
            //call useobject
            UseObject(heldRight);
        }


        if (context.canceled)
        {
            //call stopobject
            StopObject(heldRight);
        }
    }

    void UseObject(GameObject heldObject)
    {
        //check if its not null
        if (heldObject != null)
        {
            //get interface from object
            useInterface = heldObject.GetComponent<IUsable>();
            //call interface.UseItem
            useInterface.UseItem(hand, pickup);
        }
    }

    void StopObject(GameObject heldObject)
    {        
        //check if its not null
        if (heldObject != null)
        {
            //get interface from object
            stopInterface = heldObject.GetComponent<IStopUsable>();
            //call interface.UseItem
            stopInterface.StopItem(hand, pickup);
        }

    }
}
