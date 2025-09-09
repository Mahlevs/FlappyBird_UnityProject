using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    private GameObject player;

    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }
}
