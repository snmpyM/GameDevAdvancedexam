using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AI_Behavior : MonoBehaviour
{
    public enum Behavior{wandering, searching, hunting, attacking}
    public Behavior currentBehavior = Behavior.wandering;

    Transform target;
    NavMeshAgent agent => GetComponent<NavMeshAgent>();

    [SerializeField] Transform[] wayPoints;
    [SerializeField] int wayPointIndex = 0;
    [SerializeField] float minimumDistance = 2f;
    
    void Start()
    {
        if(wayPoints.Length ==0)
        {
            Debug.LogError("Set at least one waypoint.");
            return;
        }

        SetBehavior(Behavior.wandering);
    }

    #region coroutines
    IEnumerator Wander()
    {
        while (true)
        {
            UpdateTarget(FindViableWaypoint());
            yield return new WaitForSeconds(1);
        }
    }

    IEnumerator HuntPlayer()
    {
        while (true)
        {
            yield return null;
        }
    }

    IEnumerator SearchingPlayer()
    {
        while (true)
        {
            yield return null;
        } 
    }
    #endregion

    #region logics

    public void SetBehavior(Behavior behaviorToSet)
    {
        StopAllCoroutines();
        currentBehavior = behaviorToSet;
        UpdateBehavior();

    }

    void UpdateBehavior()
    {
        switch (currentBehavior)
        {
            case Behavior.wandering:
            StartCoroutine(Wander());
                break;

            case Behavior.searching:
                break;
            
            case Behavior.hunting:
                break;
            
            case Behavior.attacking:
                break;

            default:
                SetBehavior(Behavior.wandering);
                break;
        }
    }

    void UpdateTarget(Transform setTarget)
    {
        target = setTarget;
        agent.destination = target.position;
    } 

    Transform FindViableWaypoint()
    {
        if(agent.remainingDistance <= minimumDistance)
        {
            wayPointIndex++;
            wayPointIndex = wayPointIndex % wayPoints.Length;

        }
        return wayPoints[wayPointIndex];
    }

    public void SetWaypoint(Transform[] listofpoints)
    {
        wayPoints = listofpoints;
        wayPointIndex = UnityEngine.Random.Range(0,wayPoints.Length);
    }

    #endregion
}
