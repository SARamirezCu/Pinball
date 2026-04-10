using UnityEngine;

public class FlipperDer : MonoBehaviour
{
    private Rigidbody _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.X))
            _rb.MoveRotation(Quaternion.Euler(0f, 25f, 0f));
        else
            _rb.MoveRotation(Quaternion.Euler(0f, -25f, 0f));
    }
}