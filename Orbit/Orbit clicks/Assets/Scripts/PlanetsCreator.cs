using SplineMesh;
using UnityEngine;

public static class PlanetsCreator
{
    public static Planet[] Create(Spline spline, Planet planet, int count)
    {
        Planet[] planets = new Planet[count];

        int planetDistributionIndex = 0;

        int forvardOffset = Mathf.CeilToInt((float)count / 2);
        int backOffset = forvardOffset - 1;

        for (int i = 0; i < count; i++)
        {
            if (i > 0)
            {
                if (planetDistributionIndex >= forvardOffset)
                {
                    planetDistributionIndex -= backOffset;
                }
                else
                {
                    planetDistributionIndex += forvardOffset;
                }
            }

            float positionOnCurve = Mathf.Lerp(0f, (float)spline.nodes.Count - 1, (float)planetDistributionIndex / (float)count);

            Vector3 planetPos = spline.GetSample(positionOnCurve).location;

            planets[i] = MonoBehaviour.Instantiate(planet, planetPos, Quaternion.identity, spline.transform)
                .SetStartPos(positionOnCurve);
        }

        return planets;
    }
}
