using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene1Loader : MonoBehaviour
{
    public void LoadScene1()
    {
        SceneManager.LoadScene("Scene1");
    }
}