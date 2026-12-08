using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    void Start()
    {
        SceneManager.UnloadSceneAsync("Platformer1");
    }
    public void OnStartClick()
    {
        SceneManager.LoadScene("Platformer1");
   }
    public void OnExitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
