using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    GameObject cam;
    public LayerMask interactLayer;
    public float rayDistance;
    RaycastHit hit;
    private void Start()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera");
    }
    public void InteractInput(InputAction.CallbackContext context)
    {
        if(context.performed)
        { 
            bool hasHit = Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, rayDistance, interactLayer);

            if(hasHit)
            {
                bool interacted = false;
                GameObject hitObject = hit.transform.gameObject;

                //get IInteractable
                IInteractable interactInterface = hitObject.GetComponent<IInteractable>();
                //call Interact from IInteractable

                if (!interacted)
                {
                    interacted = true;
                    interactInterface.Interact();
                }
            }
        }
    }
}
