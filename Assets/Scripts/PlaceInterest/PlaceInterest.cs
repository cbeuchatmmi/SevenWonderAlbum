using System;
using System.Linq;
using UnityEngine;

public class PlaceInterest : MonoBehaviour
{
    [SerializeField] private Material visibleMaterial;
    [SerializeField] private Material invisibleMaterial;
    [SerializeField] private Camera mainCamera;
    
    [SerializeField] private PlaceInterestSO placeInterestSO;


    private void Start()
    {
        ResetPlaceInterest();
    }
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

    private void ResetPlaceInterest()
    {
        placeInterestSO.isFind = false;
        //placeInterestSO.pathScreenshots.Clear();
    }
    private bool IsVisible()
    {
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(mainCamera);
        return planes.All(plane => plane.GetDistanceToPoint(transform.position) >= 0);
    }

    public void CheckScreenshot()
    {
        if (IsVisible())
            placeInterestSO.isFind = true;
    }
    
    public void PrintPlaceInterestFind()
    {
        if (placeInterestSO.isFind)
            Debug.Log(placeInterestSO.name + " " + placeInterestSO.description + " " + placeInterestSO.isFind + " " + placeInterestSO.pathScreenshots[0]);
    }
}
