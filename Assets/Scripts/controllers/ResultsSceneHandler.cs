using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultsSceneHandler : MonoBehaviour
{
    public void OnMenuClick()
    {
        SceneManager.LoadScene("StartScene");
    }
}
