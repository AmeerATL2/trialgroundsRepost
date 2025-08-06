using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;
    public static int enemiesAlive = 0;

    void Awake()
    {
        Instance = this;
        enemiesAlive = 0; // Reset on new scene start
    }

    public void EnemyDied()
    {
        enemiesAlive--;
        Debug.Log("Enemy died. Enemies left: " + enemiesAlive);

        if (enemiesAlive <= 0)
        {
            SceneManager.LoadScene("Victory");
        }
    }
}
