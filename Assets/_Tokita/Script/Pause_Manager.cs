using System;
using UnityEngine;

public class Pause_Manager : MonoBehaviour
{
    public static event Action<Pause_Manager> _Pause;

    public static bool IsPosed { get; private set; }




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
