using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlaceInterest", menuName = "SO/PlaceInterest", order = 0)]
public class PlaceInterestSO : ScriptableObject
{
    public string name;
    public string description;
    public List<string> pathScreenshots;
    public bool isFind; 
}
