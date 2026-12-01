using UnityEngine;

public static class PromptPlacer
{
    /// Moves a world-space prompt in front of the player's headset and turns it to face them.
    public static void PlaceInFrontOfPlayer(GameObject prompt, float distance = 1.8f, float heightOffset = -0.1f)
    {
        if (prompt == null) return;

        var cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("[PromptPlacer] No camera tagged MainCamera, so the prompt was not moved.");
            return;
        }

        // UI is positioned by its canvas, so move the root canvas, not the prompt inside it
        var canvas = prompt.GetComponentInParent<Canvas>();
        Transform target = prompt.transform;
        if (canvas != null)
        {
            canvas = canvas.rootCanvas;
            if (canvas.renderMode != RenderMode.WorldSpace)
            {
                Debug.LogWarning("[PromptPlacer] Canvas '" + canvas.name + "' is " + canvas.renderMode +
                                ". Set it to World Space so it can be placed in front of the player.");
                return;
            }
            target = canvas.transform;
        }

        Vector3 fwd = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up);
        if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward;
        fwd.Normalize();

        Vector3 pos = cam.transform.position + fwd * distance;
        pos.y = cam.transform.position.y + heightOffset;

        target.SetPositionAndRotation(pos, Quaternion.LookRotation(fwd));
    }
}