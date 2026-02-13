using UnityEngine;

[CreateAssetMenu(fileName = "SimulationParameters", menuName = "ScriptableObjects/SimulationParameters")]
public class SimulationParameters : ScriptableObject
{
    public float TimeScale = 1.0f;
    public string SimulationName = "";
    public float dt = 0.02f; // Simulation time step in seconds
    public float StartTime = 0;
    public float EndTime = 300; // 5 minutes

    [Header("M/M/1 Queue Parameters")]
    public float lambda = 24; // Arrival rate (customers/sec)
    public float mu = 40;     // Service rate (customers/sec)
}
