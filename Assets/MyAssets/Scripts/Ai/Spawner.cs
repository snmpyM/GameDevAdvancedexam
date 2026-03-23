using UnityEditor.Rendering;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject[] enemys;
    [SerializeField] Transform[] points;
    [SerializeField] int enemyAmount = 30;

    void FixedUpdate()
    {
        CheckAmount();
    }

    void CheckAmount()
    {
        if(transform.childCount <= enemyAmount)
        {
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        int tempEnemyInt = Random.Range(0,enemys.Length);
        int tempLocationInt = Random.Range(0,points.Length);

        GameObject enemyClone = Instantiate(enemys[tempEnemyInt],points[tempLocationInt].position,points[tempLocationInt].rotation);
        enemyClone?.GetComponent<AI_Behavior>().SetWaypoint(points);
        enemyClone.transform.parent = transform;
    }
}
