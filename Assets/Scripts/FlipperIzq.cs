using UnityEngine;

public class FlipperIzq : MonoBehaviour
{
    private Rigidbody _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.Z))
            _rb.MoveRotation(Quaternion.Euler(0f, -25f, 0f));
        else
            _rb.MoveRotation(Quaternion.Euler(0f, 25f, 0f));
    }
}
