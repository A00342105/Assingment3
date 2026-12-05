using UnityEngine;
using UnityEngine.SceneManagement;

public class scenecontroller : MonoBehaviour
{

    public static scenecontroller instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void nextlevel()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void loadscene(string scenename)
    {
        SceneManager.LoadSceneAsync(scenename);
    }
}