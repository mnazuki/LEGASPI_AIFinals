using UnityEngine;
using UnityEngine.SceneManagement;

namespace Platformer
{
    public class MainMenuScript : MonoBehaviour
    {
        public void PlayGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        public void QuitGame()
        {
            Application.Quit();
        }
    }
}
