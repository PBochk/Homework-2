using UnityEngine;
using System;

[Serializable]
public class Orbit
{
    [Header ("Unchangable while running")] 
    [SerializeField] public float radius;
    [SerializeField] public int satelliteCount;
    [SerializeField] public Distribution distribution;

    [Header("Changable")]
    [SerializeField] public float rotationSpeed;
    [SerializeField] public Quaternion rotationAngle;

    [HideInInspector] public GameObject center;
    [HideInInspector] public Quaternion oldRotationAngle;
}
