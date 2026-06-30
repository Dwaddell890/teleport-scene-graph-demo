using UnityEngine;
using UnityEngine.SceneManagement; // Required for changing scenes

public class SceneTeleporter : MonoBehaviour
{
    [Header("Scene Setup")]
    [SerializeField] private string sceneToLoad; // Name of the target scene

    private void OnTriggerEnter(Collider other)
    {
        // Check if the colliding object is the player
        if (other.CompareTag("Player"))
        {
            TeleportToScene();
        }
    }

    private void TeleportToScene()
    {
        // Check if the scene name field is not empty
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.LogWarning("Target scene name is empty! Please assign it in the Inspector.");
        }
    }
}
