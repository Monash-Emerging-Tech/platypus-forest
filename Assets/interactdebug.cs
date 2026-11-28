using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractDebug : MonoBehaviour
{
    [SerializeField] private InputActionReference confirmAction;

    private IEnumerator Start()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(1f);
            Debug.Log("[InteractDebug] Interact enabled: " + confirmAction.action.enabled
                      + " | timeScale: " + Time.timeScale);
        }
    }
}

