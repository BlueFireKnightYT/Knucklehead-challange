using UnityEngine;

public interface IUsable
{
    void UseItem(Direction hand, PickupDrop pickupScript);
}

public interface IStopUsable
{
    void StopItem(Direction hand, PickupDrop pickupScript);
}

public interface IInteractable
{
    void Interact();
}