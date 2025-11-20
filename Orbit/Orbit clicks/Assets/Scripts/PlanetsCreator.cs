using SplineMesh;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PlanetsCreator 
{
    public static Queue<Planet> Create(Spline spline, Planet planet, int count)
    {
        Queue<Planet> planets = new Queue<Planet>();

        int j = 0;

        for (int i = 0; i < count; i++)
        {
            if (i > 0)
            {
                if (j >= count / 2)
                    j -= 2;
                else
                    j += 3;
            }

            float positionOnCurve = Mathf.Lerp(0f, (float)spline.nodes.Count - 1, (float)j / (float)count);

            Vector3 planetPos = spline.GetSample(positionOnCurve).location;

            planets.Enqueue( MonoBehaviour.Instantiate(planet, planetPos, Quaternion.identity, spline.transform)
                .SetStartPos(positionOnCurve));
        }

        return planets;
    }
}
