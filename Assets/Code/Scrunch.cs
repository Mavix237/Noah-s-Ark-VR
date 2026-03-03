using UnityEngine;
using UnityEngine.XR;

public class Scrunch : MonoBehaviour
{
    float speed = 1.5f;
    public Transform rightHand;
    Vector3 offset;
    Vector3 newPosition;

    private void Update()
    {
        InputDevices.GetDeviceAtXRNode(XRNode.RightHand).TryGetFeatureValue(CommonUsages.triggerButton, out bool trigger);
        if (trigger)
        {
            newPosition -= (rightHand.position - offset) * speed;
            newPosition.y = transform.position.y;
            transform.position = newPosition;
        }
        offset = rightHand.position;
    }
}