using UnityEngine;

public class Paddle : MonoBehaviour
{
    public float speed = 10f;
    public float limitX = 7.5f; // Ajusta según el tamaño de tu cámara

    void Update()
    {
        float move = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        Vector3 newPos = transform.position + new Vector3(move, 0, 0);

        // Limitar dentro de la pantalla
        newPos.x = Mathf.Clamp(newPos.x, -limitX, limitX);
        transform.position = newPos;
    }
}
