using UnityEngine;

public class CubeData : MonoBehaviour
{
    [SerializeField] private double _splitChance = 1.0;

    [SerializeField] private int _splitLevel = 0;

    public double SplitChance => _splitChance;
    public int SplitLevel => _splitLevel;

    public void Initialize(double chance, int level)
    {
        _splitChance = chance;
        _splitLevel = level;
    }
}