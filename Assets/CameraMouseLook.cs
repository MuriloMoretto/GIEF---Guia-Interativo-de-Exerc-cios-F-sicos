using UnityEngine;

public class CameraMouseLook : MonoBehaviour
{
    public float sensibilidade = 2f;

    private float rotacaoX = 0f;
    private Transform jogador;

    void Start()
    {
        // Pega o objeto pai (jogador) automaticamente
        jogador = transform.parent;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Rotação horizontal — gira o jogador inteiro
        float mouseX = Input.GetAxis("Mouse X") * sensibilidade;
        jogador.Rotate(Vector3.up * mouseX);

        // Rotação vertical — só a câmera inclina
        rotacaoX -= Input.GetAxis("Mouse Y") * sensibilidade;
        rotacaoX = Mathf.Clamp(rotacaoX, -80f, 80f);
        transform.localRotation = Quaternion.Euler(rotacaoX, 0f, 0f);
    }
}