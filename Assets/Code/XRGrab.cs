using System.Collections;
using UnityEngine;
using UnityEngine.XR;

public class XRGrab : MonoBehaviour
{
    private float launchForce = 5;
    private float raycastDist = 50;

    public Transform holdPoint;
    public LayerMask grabbableLayer;
    public Material glowMat;
    public XRNode handRole = XRNode.LeftHand;

    private Transform hoverObject = null;
    private Renderer[] hoverRenderers;
    private Material[] baseMats;
    private Transform heldObject = null;
    private Rigidbody heldRigidbody = null;
    private bool gripState = false;
    private Vector3 heldObjectOriginalScale;


    void Update()
    {
        InputDevices.GetDeviceAtXRNode(handRole).TryGetFeatureValue(CommonUsages.gripButton, out bool grip);

        if (grip && !gripState)
        {
            if (hoverObject != null && heldObject == null)
            {
                StartCoroutine(PickUpObject(hoverObject));
            }
        }
        else if (!grip && gripState && heldObject != null)
        {
            LaunchObject();
        }

        gripState = grip;
    }

    private void FixedUpdate()
    {
        if (heldObject != null) return;

        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, raycastDist, grabbableLayer))
        {
            Transform hitRoot = GetGrabbableRoot(hit.transform);

            if (hitRoot != null && hoverObject != hitRoot)
            {
                RestoreHover();

                hoverObject = hitRoot;
                hoverRenderers = hoverObject.GetComponentsInChildren<Renderer>();
                baseMats = new Material[hoverRenderers.Length];

                for (int i = 0; i < hoverRenderers.Length; i++)
                {
                    baseMats[i] = hoverRenderers[i].material;
                    hoverRenderers[i].material = glowMat;
                }
            }
        }
        else
        {
            RestoreHover();
        }
    }

    Transform GetGrabbableRoot(Transform t)
    {
        while (t != null)
        {
            if (((1 << t.gameObject.layer) & grabbableLayer) != 0)
                return t;
            t = t.parent;
        }
        return null;
    }

    void RestoreHover()
    {
        if (hoverObject != null && hoverRenderers != null)
        {
            for (int i = 0; i < hoverRenderers.Length; i++)
            {
                if (hoverRenderers[i] != null && baseMats[i] != null)
                    hoverRenderers[i].material = baseMats[i];
            }
        }
        hoverObject = null;
        hoverRenderers = null;
        baseMats = null;
    }

    IEnumerator PickUpObject(Transform _trans)
{
    RestoreHover();

    heldObject = _trans;
    heldRigidbody = heldObject.GetComponent<Rigidbody>();

    if (heldRigidbody == null)
        heldRigidbody = heldObject.GetComponentInParent<Rigidbody>();

    if (heldRigidbody == null)
    {
        Debug.LogError("No Rigidbody found on: " + _trans.name);
        heldObject = null;
        yield break;
    }

    Physics.IgnoreCollision(heldObject.GetComponent<Collider>(), GetComponentInParent<Collider>(), true);

    heldRigidbody.isKinematic = true;

    float t = 0;
    while (t < .5f)
    {
        heldRigidbody.MovePosition(Vector3.Lerp(heldRigidbody.position, holdPoint.position, t));
        t += Time.fixedDeltaTime;
        yield return new WaitForFixedUpdate();
    }
    SnapToHand();
}

    void SnapToHand()
{
    heldObjectOriginalScale = heldObject.lossyScale;

    Grabbable grabbable = heldObject.GetComponent<Grabbable>();

    heldObject.parent = holdPoint;

    if (grabbable != null && grabbable.gripPoint != null)
    {
        // offset so gripPoint aligns with holdPoint
        heldObject.localPosition = -grabbable.gripPoint.localPosition;
        heldObject.localRotation = Quaternion.Inverse(grabbable.gripPoint.localRotation);
    }
    else
    {
        heldObject.localPosition = Vector3.zero;
        heldObject.localRotation = Quaternion.identity;
    }

    Vector3 parentScale = holdPoint.lossyScale;
    heldObject.localScale = new Vector3(
        heldObjectOriginalScale.x / parentScale.x,
        heldObjectOriginalScale.y / parentScale.y,
        heldObjectOriginalScale.z / parentScale.z
    );
}

    void LaunchObject()
    {
        StopAllCoroutines();
        SnapToHand();

        heldRigidbody.isKinematic = false;
        heldRigidbody.linearVelocity = Vector3.zero;
        heldRigidbody.AddForce(transform.forward * launchForce, ForceMode.VelocityChange);

        heldObject.parent = null;
        heldObject.localScale = heldObjectOriginalScale;
        StartCoroutine(LetGo());
    }

    IEnumerator LetGo()
{
    yield return new WaitForSeconds(.1f);
    
    // re-enable collision when released
    if (heldObject != null)
        Physics.IgnoreCollision(heldObject.GetComponent<Collider>(), GetComponentInParent<Collider>(), false);
    
    heldObject = null;
}

    public bool IsHolding()
    {
        return heldObject != null;
    }
}