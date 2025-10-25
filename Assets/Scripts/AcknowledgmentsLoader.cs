using UnityEngine;
using UnityEngine.SceneManagement;

public class AcknowledgmentsLoader : MonoBehaviour
{
    public void LoadAcknowledgments()
    {
        SceneManager.LoadScene("Acknowledgments");
    }
}
