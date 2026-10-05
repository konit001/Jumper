using System.Collections.Generic;
using UnityEngine;


public class WaypointManager : MonoBehaviour
{
    public static WaypointManager instance;
    
    void Awake()
    {
        instance = this;
    }

    public PlayerWaypoint StartWaypoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartWaypoint = FindFirstObjectByType<PlayerWaypoint>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
