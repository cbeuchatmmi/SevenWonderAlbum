using System;
using System.Linq;
using UnityEngine;

public class PlaceInterestManager : MonoBehaviour
{
    [SerializeField] private PlaceInterest[] placeInterests;

    public static PlaceInterestManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != null)
        {
            Destroy(Instance);
        }
    }

    public void GetPlaceInterest()
    {
        foreach (var placeInterest in placeInterests)
        {
            placeInterest.CheckScreenshot();
            placeInterest.PrintPlaceInterestFind();
        }
    }
}
