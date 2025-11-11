using UnityEngine;

public class PlataformaMovil : MonoBehaviour
{
    public GameObject[] puntos;
    public float plataformaVelocidad = 2;
    private int puntosIndex = 0;


    // Update is called once per frame
    void Update()
    {
        movimientoPlataforma();
    }

    void movimientoPlataforma()
    {
        if (Vector3.Distance(transform.position, puntos[puntosIndex].transform.position) < 0.1f)
        {
            puntosIndex++;

            if (puntosIndex >= puntos.Length)
            {
                puntosIndex = 0;
            }
        }
        transform.position = Vector3.MoveTowards(transform.position, puntos[puntosIndex].transform.position, Time.deltaTime * plataformaVelocidad);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.SetParent(transform);
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.SetParent(null);
        }
    }
}
