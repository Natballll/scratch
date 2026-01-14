using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadNextScene : MonoBehaviour
{
    // // Public function to load the next scene by its index
    // public void LoadNextScene()
    // {
    //     // Load the scene with the next index in the Build Settings list
    //     SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    // }

    public string sceneName;

    // Optional: Public function to load a specific scene by name
    public void LoadSceneByName()
    {
        SceneManager.LoadScene(sceneName);
    }
}