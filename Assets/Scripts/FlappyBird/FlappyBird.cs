using UnityEngine;

public class FlappyBird : MonoBehaviour
{

    public float impulso;

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {

        }
    }
}
