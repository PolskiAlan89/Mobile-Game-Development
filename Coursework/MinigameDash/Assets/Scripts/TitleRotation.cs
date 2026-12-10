using System;
using UnityEngine;

public class TitleRotation : MonoBehaviour
{
    float amplitude = 10f;
    float frequency = 1f;
    void Update()
    {
        float angle = Mathf.Sin(Time.time * frequency) * amplitude;
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.rotation = Quaternion.identity * rotation;
    }
}
