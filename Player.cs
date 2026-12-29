using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    private int health = 100; //Переменная которая хранит кол-во жизней

    public AudioSource audioSource;

    public AudioClip damageSound;
    //Метод нанесения урона игроку
    public void TakeDamage(int damage)
    {
        health -= damage;
        print("Здоровье игрока: " + health);

        
        if (health > 0)
        {
            audioSource.PlayOneShot(damageSound);
        }
        else
        {
            int sceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(sceneIndex);
        }
        
    }
}
