using System;
using System.Linq;
using UnityEngine;

public class testPlaceInterest : MonoBehaviour
{
    [SerializeField] private Material visibleMaterial;
    [SerializeField] private Material invisibleMaterial;
    [SerializeField] private Camera mainCamera;

    private void FixedUpdate()
    {
        if (IsVisible())
        {
            gameObject.GetComponent<Renderer>().material = visibleMaterial;
        }
        else
        {
            gameObject.GetComponent<Renderer>().material = invisibleMaterial;
        }
    }

    private bool IsVisible()
    {
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(mainCamera);
        return planes.All(plane => plane.GetDistanceToPoint(transform.position) >= 0);
    }
}
