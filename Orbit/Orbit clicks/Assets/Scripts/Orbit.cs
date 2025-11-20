using SplineMesh;
using UnityEngine;

public class Orbit : MonoBehaviour
{
    [SerializeField] private Planet _referencePlanet;
    [SerializeField] private float _speed;
    [SerializeField] private int maxCountOfPlanets = 6;

    private Planet[] _planets;
    private Spline _spline;


    private void Start()
    {
        _spline = GetComponent<Spline>();
        _planets = new Planet[maxCountOfPlanets];

        int planetDistributionIndex = 0;

        int forvardOffset = _planets.Length / 2;
        int bavkOffset = forvardOffset - 1;

        for (int i = 0; i < _planets.Length; i++)
        {
            if (i > 0)
            {
                if (planetDistributionIndex >= forvardOffset)
                    planetDistributionIndex -= bavkOffset;
                else
                    planetDistributionIndex += forvardOffset;
            }

            float positionOnCurve = Mathf.Lerp(0f, (float)_spline.nodes.Count - 1, (float)planetDistributionIndex / (float)_planets.Length);

            Vector3 planetPos = _spline.GetSample(positionOnCurve).location;

            _planets[i] = Instantiate(_referencePlanet, planetPos, Quaternion.identity).SetStartPos(positionOnCurve);
            _planets[i].gameObject.SetActive(false);

            Debug.Log($"J={planetDistributionIndex}");
        }
    }

    private void Update()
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
