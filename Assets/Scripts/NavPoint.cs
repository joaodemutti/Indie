using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NavPoint : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public List<NavPoint> navPoints = new List<NavPoint>();
    public string PathName = "Citizen";
    void Start()
    {
        gameObject.SetActive(false);
    }
    public void NavLink()
    {
        NavLink(Vector3.right);
        NavLink(Vector3.left);
        NavLink(Vector3.forward);
        NavLink(Vector3.back);
    }
    void NavLink(Vector3 direction)
    {
        if (Physics.Raycast(transform.position, direction, out RaycastHit hit, Mathf.Infinity, LayerMask.GetMask("Nav")))
        {
            var nav = hit.collider.gameObject.GetComponent<NavPoint>();
            if (nav != null & nav.PathName == PathName)
                if(!navPoints.Exists(p=>p==nav))
                    navPoints.Add(nav);
        }
    }

    public NavPoint SortNav(NavPoint last)
    {
        if (navPoints.Count() == 1)
            return navPoints[0];
        else if (navPoints.Count() == 0)
            return null;

        var points = navPoints.Where(p => p != last);
        
        int index = Random.Range(0, points.Count());
        return points.ElementAt(index);
    }

}
