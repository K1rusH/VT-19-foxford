using UnityEngine;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    public int minutes;
    public float seconds;

    void Update()
    {
        seconds -= Time.deltaTime;

        print(minutes + ":" + seconds);

        if (seconds <= 0)
        {
            if (minutes > 0)
            {
                seconds = 59;

                minutes--;
            }
            else
            {
                int sceneIndex = SceneManager.GetActiveScene().buildIndex;
                SceneManager.LoadScene(sceneIndex);
            }
        }
    }
}
