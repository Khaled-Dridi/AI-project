using UnityEngine;
using UnityEngine.Events;
public interface ICell
{
    public HealthBase Health { get; }
    public int CellDamage { get; }
    public GameObject gameObject { get; }
}