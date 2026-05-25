using UnityEngine;

public class movimentacao : MonoBehaviour
{
    public float velocidade = 5f;
    public float gravidade = -9.8f;

    private CharacterController controller;
    private float velocidadeY = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Movimento
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 movimento = transform.right * moveX + transform.forward * moveZ;
        
        // Gravidade
        velocidadeY += gravidade * Time.deltaTime;
        movimento.y = velocidadeY;

        controller.Move(movimento * velocidade * Time.deltaTime);

        // Reseta gravidade ao tocar no chão
        if (controller.isGrounded)
            velocidadeY = 0f;
    }
}