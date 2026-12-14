using System;
using UnityEngine;

[Serializable]
public struct ZoneCameraAngle
{
    public float pitch, yaw, distance;
}

[Serializable]
public class Station
{
    public string title, meshPrefix;
    public int capacity;
    public int[] occupancy, entries;
    public ZoneCameraAngle camera;
    [NonSerialized] public Bounds bounds;
    public int People => occupancy[occupancy.Length - 1];
    public int Visits => System.Linq.Enumerable.Sum(entries);
    public int PeakHour => 8 + Array.IndexOf(occupancy, System.Linq.Enumerable.Max(occupancy));
}

public class TwinSettings : ScriptableObject
{
    public string site;
    [Range(-90,90)] public float latitude;
    [Range(-180,180)] public float longitude;
    public Station[] stations;
    public Sprite[] icons;
}
