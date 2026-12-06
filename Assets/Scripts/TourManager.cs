using UnityEngine;
using UnityEngine.SceneManagement;

public class TourManager : MonoBehaviour
{
    // Call this from the Button's OnClick event
    public void GoToNextLocation(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
