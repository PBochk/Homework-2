using UnityEngine;
using System.Collections.Generic;

public class SpinMeRound : MonoBehaviour
{
    [SerializeField] private GameObject satellite;
    [SerializeField] private List<Orbit> orbits;
    private const float CLOSE_DISTRIBUTION_ANGLE = 5 * Mathf.Deg2Rad;

    private void Awake()
    {
        SpawnSatellites(orbits);
    }

    private void SpawnSatellites(List<Orbit> orbits)
    {
        foreach (var orbit in orbits)
        {
            orbit.center = Instantiate(new GameObject(), transform);
            var evenDistiributionAngle = Mathf.PI * 2 / orbit.satelliteCount;
            var angle = (orbit.distribution == Distribution.Even) ? evenDistiributionAngle : CLOSE_DISTRIBUTION_ANGLE;
            for (int i = 0; i < orbit.satelliteCount; i++)
            {
                SpawnSatellite(orbit, satellite, angle * i);
            }
        }
    }

    private void SpawnSatellite(Orbit orbit, GameObject satellite, float angle)
    {
        Instantiate(satellite,
            new Vector3(orbit.radius * Mathf.Sin(angle),
            orbit.center.transform.position.y,
            orbit.radius * Mathf.Cos(angle)),
            Quaternion.identity).transform.SetParent(orbit.center.transform);
    }

    private void FixedUpdate()
    {
        foreach (var orbit in orbits)
        {
            UpdateAngles(orbit);
            RotateSatellites(orbit.center.transform, orbit.rotationSpeed);
        }
    }

    private void UpdateAngles(Orbit orbit)
    {
        if (orbit.oldRotationAngle != orbit.rotationAngle)
        {
            orbit.center.transform.rotation = orbit.rotationAngle;
            orbit.oldRotationAngle = orbit.rotationAngle;
        }
    }

    private void RotateSatellites(Transform centerTransform, float rotationSpeed)
    {
        centerTransform.RotateAround(centerTransform.position, centerTransform.up, rotationSpeed * Time.fixedDeltaTime);
    }
}
