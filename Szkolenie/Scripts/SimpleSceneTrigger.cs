using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public class SimpleSceneTrigger : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string sceneToLoad;

    [Header("Trigger Settings")]
    [SerializeField] private string requiredTag = "Player";

    private Collider triggerCollider;

    private void Awake()
    {
        triggerCollider = GetComponent<Collider>();
        triggerCollider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(requiredTag))
            return;

        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogWarning("SimpleSceneTrigger: Scene name is empty!", this);
            return;
        }

        SceneManager.LoadScene(sceneToLoad);
    }
}