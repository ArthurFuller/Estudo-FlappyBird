using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{

    public FlappyBird player;

    void Start()
    {
        player = FindAnyObjectByType<FlappyBird>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
        {
            StartCoroutine(Restart());
        }
    }

    IEnumerator Restart()
    {
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
