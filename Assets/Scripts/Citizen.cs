using System;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class Citizen : MonoBehaviour
{
    private NavPoint last,nav;
    private NavMeshAgent agent;
    private bool _isWalking = true;
    public bool IsWalking
    {
        get => _isWalking;
        set {
            if (value && !_isWalking)
                Walk();
            _isWalking = value;
        }
    }
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        Walk();
    }
    void Update()
    {
        if (IsWalking ) {
            if(!agent.pathPending && agent.enabled && agent.remainingDistance < 1.2f)
            {
                var newNav = nav?.SortNav(last);

                if (newNav == null)
                    IsWalking = false;
                else
                {
                    last = nav;
                    nav = newNav;
                    agent.SetDestination(nav.transform.position);
                }
            }
        }
    }

    public void Walk()
    {
        nav = FindObjectsByType<NavPoint>(FindObjectsInactive.Include,FindObjectsSortMode.None)
            .Where(p => p.PathName == "Citizen")
            .OrderBy(p => Vector3.Distance(transform.position, p.transform.position))
            .FirstOrDefault();

        agent.SetDestination(nav.transform.position);
    }
}
