using UnityEngine;

/// Put this on the World Space PromptCanvas. While any prompt under it is active,
/// the canvas hovers in front of the headset and smoothly follows where the player looks.
public class PromptCanvas : MonoBehaviour
{
    [SerializeField] private float distance = 1.8f;       // metres in front of the eyes
    [SerializeField] private float heightOffset = -0.1f;  // slightly below the centre of view
    [SerializeField] private float followSpeed = 6f;      // higher = tighter, lower = floatier

    private bool _wasShowing;

    private void LateUpdate()
    {
        if (!AnyChildActive())
        {
            _wasShowing = false;
            return;
        }

        var cam = Camera.main;
        if (cam == null) return;

        Vector3 targetPos = cam.transform.position
                          + cam.transform.forward * distance
                          + cam.transform.up * heightOffset;
        Quaternion targetRot = Quaternion.LookRotation(targetPos - cam.transform.position, Vector3.up);

        if (!_wasShowing)
        {
            // Appear right in front of the player instead of swooping in from where it was
            transform.SetPositionAndRotation(targetPos, targetRot);
            _wasShowing = true;
            return;
        }

        float t = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
        transform.SetPositionAndRotation(
            Vector3.Lerp(transform.position, targetPos, t),
            Quaternion.Slerp(transform.rotation, targetRot, t));
    }

    private bool AnyChildActive()
    {
        for (int i = 0; i < transform.childCount; i++)
            if (transform.GetChild(i).gameObject.activeSelf) return true;
        return false;
    }
}