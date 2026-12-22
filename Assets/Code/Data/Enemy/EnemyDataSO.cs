using UnityEngine;

[CreateAssetMenu(menuName = "Game/Enemies", fileName = "EnemyDataSO_")]
public class EnemyDataSO : ScriptableObject
{
    [SerializeField] private float health;
    [SerializeField] private float damage;
    [SerializeField] private float moveSpeed;
    [SerializeField] private EnemyTargetMode enemyTargetMode;
}
