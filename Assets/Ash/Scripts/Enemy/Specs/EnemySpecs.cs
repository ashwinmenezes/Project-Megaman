using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New EnemySpecs", menuName = "Ash/EnemySpecs", order = 1)]
[System.Serializable]
public class EnemySpecs : ScriptableObject
{
    [SerializeField] public bool CanMove;
    [SerializeField] public bool CanJump;
    [SerializeField] public bool CanDropLedge;
    [SerializeField] public bool CanRotateGun;
    [SerializeField] public bool CanShoot;
}
