
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Rigidbody))]
public class MassScaler : MonoBehaviour
{
    [Header("Mass")]
    [Range(1f, 10f)]
    public float mass = 10f;

    public float minMass = 1f;
    public float maxMass = 10f;

    [Header("Scale")]
    public float minScale = 0.15f;
    public float maxScale = 0.5f;

    private Vector3 initialScale;

    void Awake()
    {
        initialScale = transform.localScale;
    }

    void OnValidate()
    {
        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb == null) return;

        rb.mass = mass;

        float t = Mathf.InverseLerp(minMass, maxMass, mass);
        float scale = Mathf.Lerp(minScale, maxScale, t);

        transform.localScale = Vector3.one * scale;
    }
}
