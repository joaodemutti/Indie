using System;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class CarCitizen : MonoBehaviour
{
    private NavPoint last,nav;
    private Car car;
    private bool _isWalking = true;
    public bool IsWalking
    {
        get => _isWalking;
        set
        {
            if (value && !_isWalking)
                Walk();
            if (!value)
                car.SetDestination(null);
            _isWalking = value;
        }
    }

    void Start()
    {
        car = GetComponent<Car>();
        if (car.passengers.Length > 0 && car.passengers[0]!= null)
            Walk();
        else 
            IsWalking = false;
    }
    void Update()
    {
        if (IsWalking ) {
            if(car.Arrived())
            {
                Debug.Log("ARRIVED");
                var newNav = nav?.SortNav(last);

                if (newNav == null)
                    IsWalking = false;
                else
                {
                    last = nav;
                    nav = newNav;
                    car.SetDestination(nav.transform.position);
                }
            }
        }
    }

    public void Walk()
    {
        nav = FindObjectsByType<NavPoint>(FindObjectsInactive.Include,FindObjectsSortMode.None)
            .Where(p => p.PathName == "Car")
            .OrderBy(p => Vector3.Distance(transform.position, p.transform.position))
            .FirstOrDefault();

        car.SetDestination(nav.transform.position);
    }
}
