using UnityEngine;

public class Drain : MonoBehaviour
{
    void OnTriggerEnter(Collider col)
    {
        Debug.Log("Entró al drain: " + col.name);

        if (col.CompareTag("Ball"))
        {
            Debug.Log("VIDA PERDIDA");
            Destroy(col.gameObject);
            GameManager.Instance.PerderVida();
        }
    }
}
