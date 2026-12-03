using UnityEngine;

public enum Axis { X, Y, Z }

public class Rotator : MonoBehaviour
{
    [SerializeField] private Axis targetAxis = Axis.Y;
    [SerializeField] private float rotationSpeed = 90f;

    private Vector3 _axisVector;

    private void Awake()
    {
        _axisVector = targetAxis switch
        {
            Axis.X => Vector3.right,
            Axis.Y => Vector3.up,
            Axis.Z => Vector3.forward,
            _ => Vector3.up
        };
    }

    private void Update()
    {
        transform.Rotate(_axisVector * (rotationSpeed * Time.deltaTime));
    }
}