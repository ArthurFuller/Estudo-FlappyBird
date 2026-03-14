using UnityEngine;

public class Cano : MonoBehaviour
{

    public float velocidade = 5f;
    public float limiteX = 6f;
    public float limiteCima, limiteBaixo;

    void Start()
    {
        
    }


    void Update()
    {
        if (transform.position.x < -limiteX)
        {
            transform.position = new Vector2(limiteX, Random.Range(limiteCima, limiteBaixo));
        }

        transform.Translate(Vector2.left * velocidade * Time.deltaTime);
    }
}
