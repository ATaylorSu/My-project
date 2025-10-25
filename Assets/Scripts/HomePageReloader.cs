using UnityEngine;
using UnityEngine.SceneManagement;

public class HomePageReloader : MonoBehaviour
{
    public void ReloadHomePage()
    {
        SceneManager.LoadScene("HomePage");
    }
}