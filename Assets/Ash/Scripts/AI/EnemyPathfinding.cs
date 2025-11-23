using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;
using System;

public class EnemyPathfinding : MonoBehaviour
{
    public bool m_PauseAI = false;

    public Vector2 dirToNextWaypoint = Vector2.zero;

    public Transform target;
    public float nextWaypointDistance = 1f;

    Path path;
    int currentWaypoint = 0;
    bool reachedEndOfPath = false;

    Seeker seeker;

    // Start is called before the first frame update
    void Start()
    {
        seeker = GetComponent<Seeker>();

        if (m_PauseAI)
            return;

        InvokeRepeating("UpdatePath", 0f, .25f);
    }

    // Update is called once per frame
    void Update()
    {
        if (m_PauseAI)
            return;

        if (path == null)
            return;

        if (currentWaypoint >= path.vectorPath.Count)   // check if at end of path
        {
            reachedEndOfPath = true;
            return;
        }
        else
        {
            reachedEndOfPath = false;
        }

        // Save direction to next waypoint towards target
        dirToNextWaypoint = (path.vectorPath[currentWaypoint] - transform.position).normalized;

        // moving to next waypoint
        float distance = Vector2.Distance(transform.position, path.vectorPath[currentWaypoint]);
        if (distance < nextWaypointDistance)
        {
            currentWaypoint++;
        }

    }

    private void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWaypoint = 0;
        }
    }

    void UpdatePath()
    {
        if (seeker.IsDone())
            seeker.StartPath(transform.position, target.position, OnPathComplete);
    }
}
