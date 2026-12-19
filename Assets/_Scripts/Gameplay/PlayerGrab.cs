using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGrab : MonoBehaviour
{
    [Header("Reference Settings")]
    //Reference Unity Engine Input System's inputs to designate interaction key.
    public InputActionReference grabAction;
    //Designate point where object will be held
    public Transform holdPoint;

    //Hidden data for the object currently being held by the player.
    private GameObject heldObject;
    [HideInInspector]
    public string carriedItemName = "Nothing";
    [HideInInspector]
    public float carriedWeight = 0f;
    public GameObject HeldObject
    {
        get { return heldObject; }
    }

    [Header("Infinite Ammo Settings")]
    public bool infiniteAmmo = false;
    public GameObject ThrowPrefab;
    public float timeDelay = 5f;
    private float timeElapsed = 0f;

    void Update()
    {
        //If designated input key is pressed then...
        if (grabAction.action.triggered && !infiniteAmmo)
        {
            //If no object is held then...
            if (heldObject == null)
            {
                TryGrab();
            }
            //Otherwise...
            else
            {
                DropObject();
            }
        }
        else if (infiniteAmmo)
        {
            if (heldObject == null)
            {
                ReloadInfAmmo();
            }
        }
    }

    void TryGrab()
    {
        ///Check for assets with overlapping colliders within a set distance of the player.
        Collider[] nearbyObjects = Physics.OverlapSphere(transform.position, 2f);

        //For each Collider in nearby assets, repeat the following code...
        foreach (Collider col in nearbyObjects)
        {
            //
            GrabObject grabObject = col.GetComponent<GrabObject>();



            //If grabObject is in range and has the attribute "playerInRange" then...
            if (grabObject != null && grabObject.playerInRange)
            {
                heldObject = col.gameObject;

                GrabObject grabData = heldObject.GetComponent<GrabObject>();
                carriedItemName = grabData.itemName;
                carriedWeight = grabData.weight;

                Rigidbody rb = heldObject.GetComponent<Rigidbody>();

                if (rb != null)
                {
                    rb.isKinematic = true;
                }

                heldObject.transform.SetParent(holdPoint);
                heldObject.transform.localPosition = Vector3.zero;

                return;
            }
        }
    }

    void DropObject()
    {
        Rigidbody rb = heldObject.GetComponent<Rigidbody>();

        heldObject.transform.SetParent(null);

        if (rb != null)
        {
            rb.isKinematic = false;
        }

        carriedWeight = 0f;
        heldObject = null;
        carriedItemName = "Nothing";
    }

    public void ReleaseHeldObject()
    {
        if (heldObject == null) return;

        heldObject.transform.SetParent(null);

        carriedItemName = "Nothing";
        carriedWeight = 0;

        heldObject = null;
    }

    //My personal cheat code.
    void ReloadInfAmmo()
    {
        if (ThrowPrefab == null)
        {
            return;
        }
        if (ThrowPrefab.GetComponent<RockProjectile>() != null)
        {
            timeElapsed += Time.deltaTime;
            if  ( timeElapsed >= timeDelay)
            {
                heldObject = Instantiate(ThrowPrefab, holdPoint.position, holdPoint.rotation);
                heldObject.transform.SetParent(holdPoint);
                //Safety check to ensure the object is positioned correctly in the player's hand.
                heldObject.transform.localPosition = Vector3.zero;

                timeElapsed = 0f;

                if (ThrowPrefab.GetComponent<GrabObject>() != null)
                {
                    GrabObject grabData = heldObject.GetComponent<GrabObject>();
                    carriedItemName = grabData.itemName;
                    carriedWeight = grabData.weight;
                }
                else
                {
                    carriedItemName = "INVALID: " + ThrowPrefab.name;
                    carriedWeight = 0f;
                }

                Rigidbody rb = heldObject.GetComponent<Rigidbody>();
                
                if (rb != null)
                {
                    rb.isKinematic = true;
                }
                

            }
        }
    }
}
