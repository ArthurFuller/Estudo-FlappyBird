using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FlappyBird : MonoBehaviour
{
    public int pontos = 0;
    public Text txtPontos;
    public float impulso;

    public bool gameOver;

    Rigidbody2D rb;
    AudioSource aud;

    void Start()
    {
        gameOver = false;

        rb = GetComponent<Rigidbody2D>();
        aud = GetComponent<AudioSource>();

    }

    void Update()
    {
        txtPontos.text = pontos.ToString();

        if (Input.GetButtonDown("Fire1"))
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, impulso, 0);
        }

        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        aud.Play();
        pontos++;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Collider"))
        {
            gameOver = true;
            Destroy(gameObject);
        }
    }

    public bool GameOver()
    {
        return gameOver;
    }


}
