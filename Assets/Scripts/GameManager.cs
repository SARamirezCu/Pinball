using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TMP_Text textScore;
    public TMP_Text textVidas;

    public GameObject ballPrefab;
    public Transform spawnPoint;

    private int _score = 0;
    private int _vidas = 3;

    void Awake() => Instance = this;

    public void AgregarScore(int puntos)
    {
        _score += puntos;
        textScore.text = "SCORE: " + _score;
    }

    public void PerderVida()
    {
        _vidas--;
        textVidas.text = "VIDAS: " + _vidas;

        Debug.Log("PerderVida llamado. Vidas: " + _vidas);

        if (_vidas > 0)
        {
            Debug.Log("Intentando respawn...");
            StartCoroutine(Respawn());
        }
        else
        {
            Debug.Log("GAME OVER");
        }
    }

    IEnumerator Respawn()
    {
        Debug.Log("Entré a Respawn");

        yield return new WaitForSeconds(1.5f);

        Debug.Log("Instanciando bola");

        GameObject nuevaBola = Instantiate(ballPrefab, spawnPoint.position, spawnPoint.rotation);

        Lanzador lanzador = FindObjectOfType<Lanzador>();

        if (lanzador != null)
        {
            Debug.Log("Reseteando lanzador");
            lanzador.ResetLauncher(nuevaBola.GetComponent<Rigidbody>());
        }
        else
        {
            Debug.LogError("NO HAY LANZADOR EN ESCENA");
        }
    }
}
