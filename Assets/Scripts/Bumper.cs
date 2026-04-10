using UnityEngine;

public class Bumper : MonoBehaviour
{
    public int puntos = 100;

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.name == "Bola")
        {
            GameManager.Instance.AgregarScore(puntos);

            // Empujar la bola hacia afuera
            Rigidbody rb = col.rigidbody;
            Vector3 dir = col.transform.position - transform.position;
            dir.y = 0f;
            rb.AddForce(dir.normalized * 8f, ForceMode.Impulse);
        }
    }
}
