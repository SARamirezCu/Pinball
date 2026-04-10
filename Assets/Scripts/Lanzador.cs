using UnityEngine;

public class Lanzador : MonoBehaviour
{
    public Rigidbody bola;
    public float fuerzaMax = 20f;

    private float _carga = 0f;
    private bool _lanzada = false;

    void Update()
    {
        if (_lanzada) return;

        if (Input.GetKey(KeyCode.Space))
            _carga = Mathf.Clamp(_carga + Time.deltaTime * 15f, 0f, fuerzaMax);

        if (Input.GetKeyUp(KeyCode.Space))
        {
            bola.AddForce(Vector3.forward * _carga, ForceMode.Impulse);
            _lanzada = true;
        }
    }

    public void ResetLauncher(Rigidbody nuevaBola)
    {
        bola = nuevaBola;
        _lanzada = false;
        _carga = 0f;
    }
}
