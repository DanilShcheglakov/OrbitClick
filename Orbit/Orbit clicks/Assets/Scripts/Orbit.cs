using SplineMesh;
using System.Collections.Generic;
using UnityEngine;

public class Orbit : MonoBehaviour
{
    [SerializeField] private Planet _referencePlanet;
    [SerializeField] private float _speed;
    [SerializeField] private int _maxCountOfPlanets = 6;

    private Planet[]  _planets;
    private Queue<Planet> _enabllePlanets;
    private Queue<Planet> _disablePlanets;

    private Spline _spline;

    private void Start()
    {
        _enabllePlanets = new Queue<Planet>();
        _disablePlanets = new Queue<Planet>();  

        _spline = GetComponent<Spline>();
        _planets = PlanetsCreator.Create(_spline, _referencePlanet, _maxCountOfPlanets);

        foreach (var planet in _planets)        
            _disablePlanets.Enqueue(planet.Deactivate());        
    }

    private void Update()
    {
        Move();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            OpenPlanet();
        }
    }

    private void OpenPlanet()
    {
        if (_disablePlanets.Count>0)        
        _enabllePlanets.Enqueue(_disablePlanets.Dequeue().Activate());        
    }

    private void Move()
    {
        foreach (var planet in _planets)
        {
            float currentPlanetRate = planet.OnOrbitPosition + _speed;

            if (currentPlanetRate > _spline.nodes.Count - 1)
                currentPlanetRate = 0f;

            CurveSample sample = _spline.GetSample(currentPlanetRate);

            planet.Move(sample.location, currentPlanetRate);
        }
    }
}
