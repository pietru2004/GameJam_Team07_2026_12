using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIBtnActions : MonoBehaviour
{

    // --- Load a specific scene asset ---
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // --- Exit game ---
    public void QuitGame()
    {
        Application.Quit();
    }

    public void RemoveObject(GameObject target)
    {
        Destroy(target);
    }
}
