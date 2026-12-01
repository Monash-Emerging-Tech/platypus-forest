using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SceneSwitcherForward : MonoBehaviour
{
    /// Tag the collider must have to trigger the prompt. Default: "Hand"
    [SerializeField] private string triggerTag = "Hand";

    /// World-space prompt shown when the player is in the zone. Must be inactive by default
    [SerializeField] private GameObject promptUI;

    /// Shared "Interact" input action
    [SerializeField] private InputActionReference confirmAction;

    /// How far in front of the player the prompt appears, and its height relative to the eyes
    [SerializeField] private float promptDistance = 1.8f;
    [SerializeField] private float promptHeightOffset = -0.1f;

    private bool _playerInZone;
    private int _handsInZone;   // both controllers are tagged "Hand", so count them

    private void OnEnable()
    {
        if (confirmAction != null)
            confirmAction.action.Enable();
    }

    private void OnDisable()
    {
        _handsInZone = 0;
        _playerInZone = false;
        HidePrompt();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(triggerTag)) return;

        _handsInZone++;
        if (_playerInZone) return;     // prompt is already showing for the other hand

        _playerInZone = true;

        if (promptUI != null)
        {
            promptUI.SetActive(true);
            PromptPlacer.PlaceInFrontOfPlayer(promptUI, promptDistance, promptHeightOffset);
            Debug.Log("[Forward] prompt=" + (promptUI != null ? promptUI.name : "NULL") +
          " | activeInHierarchy=" + (promptUI != null && promptUI.activeInHierarchy) +
          " | prompt pos=" + (promptUI != null ? promptUI.transform.position.ToString() : "-") +
          " | camera pos=" + (Camera.main != null ? Camera.main.transform.position.ToString() : "none"));
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(triggerTag)) return;

        _handsInZone = Mathf.Max(0, _handsInZone - 1);
        if (_handsInZone > 0) return;  // the other hand is still inside

        _playerInZone = false;
        HidePrompt();
    }

    private void Update()
    {
        if (!_playerInZone || confirmAction == null) return;

        if (confirmAction.action.WasPressedThisFrame())
            OnConfirmPressed();
    }

    /// Loads the next scene by build index and saves "Entry" as the spawn point
    private void OnConfirmPressed()
    {
        HidePrompt();

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        Debug.Log("[SceneSwitcherForward] Loading next index: " + nextIndex);

        PlayerPrefs.SetString("SpawnPoint", "Entry");
        PlayerPrefs.Save();

        if (SceneController.instance != null)
            SceneController.instance.LoadScene(nextIndex);
        else
            Debug.LogError("[SceneSwitcherForward] SceneController.instance is null!");
    }

    private void HidePrompt()
    {
        if (promptUI != null)
            promptUI.SetActive(false);
    }
}