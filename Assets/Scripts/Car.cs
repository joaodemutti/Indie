using NUnit.Framework.Internal.Commands;
using System;
using System.Linq;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody),typeof(NavMeshObstacle))]
public class Car : MonoBehaviour
{
    public GameObject[] passengers = new GameObject[1];
    private bool playable => passengers.Length>0&&(passengers[0]?.GetComponent<Playable>()?.playable??false);
    private Vector3? destination;
    private Outline outline;
    private bool _selected;
    private float maxSpeed = 30f,speed=5f;
    private Rigidbody rb;
    private bool IsGrounded;
    private bool arrived;
    private CarCitizen citizen;
    private DateTime lastCommand;
    private MeshCollider collider;
    private List<Vector3> path;
    private int current;
    private void Next()
    {
        var next = path.ElementAt(0);
        path.RemoveAt(0);
        destination =  next;
    }
    private bool _backward;
    private bool Backward
    {
        get => _backward;
        set {
            _backward = value;
            if(!value)
                lineRenderer.enabled = false;
        }
    }
    private bool goingBackward;
    private LineRenderer lineRenderer;
    private int pathSteps = 15;
    private float timeStep = 0.1f;
    public bool Selected
    {
        get => _selected;
        set
        {
            if (!value)
                Backward = false;

            _selected = value;
            if (outline != null)
                outline.enabled = value;
        }
    }
    private bool IsCitizen
    {
        get => citizen?.IsWalking ?? false;
        set
        {
            if (citizen == null)
                return;
            citizen.IsWalking = value;
            if (!value)
                lastCommand = DateTime.Now;
        }
    }
    public bool Arrived()
    {
        return arrived&&path == null;
    }
    void Start()
    {
        collider = GetComponent<MeshCollider>();
        citizen = GetComponent<CarCitizen>();
        rb = GetComponent<Rigidbody>();
        outline = GetComponent<Outline>();
        lineRenderer = FindObjectsByType<LineRenderer>(FindObjectsSortMode.None).Where(o => o.name == "ReverseArrow").FirstOrDefault();
    }

    private void DrawReversePath(Vector3 target)
    {
        Vector3 currentPosition = transform.position - (rb.transform.forward * 3.5f);
        Quaternion rotation = transform.rotation;

        Vector3 flatTarget = new Vector3(target.x,transform.position.y,target.z);

        Vector3 horizontalVelocity, currentVelocity;
        horizontalVelocity = currentVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0;

        Vector3 lookDirection = flatTarget - transform.position;
        lookDirection.y = 0f;

        Vector3[] pathPoints = new Vector3[pathSteps];

        Vector3 simulatedPosition = currentPosition;
        Vector3 simulatedVelocity = currentVelocity;
        Vector3 simulatedHorizontalVelocity = horizontalVelocity;
        Quaternion simulatedRotation = rotation;

        for (int i = 0; i < pathSteps; i++)
        {
            // Apply your logic:

            if (lookDirection.sqrMagnitude > 0.01f)
            {
                Vector3 backwardLookDirection = -lookDirection;
                Quaternion targetRotation = Quaternion.LookRotation(backwardLookDirection);
                simulatedRotation = Quaternion.RotateTowards(simulatedRotation, targetRotation, 130f * timeStep);
            }

            Vector3 forward = simulatedRotation * Vector3.forward;
            Vector3 backwardVelocity = -forward * simulatedHorizontalVelocity.magnitude / 2f;

            simulatedHorizontalVelocity = Vector3.RotateTowards(simulatedHorizontalVelocity, backwardVelocity, 2 * timeStep, float.MaxValue);

            simulatedVelocity = new Vector3(simulatedHorizontalVelocity.x, simulatedVelocity.y, simulatedHorizontalVelocity.z);

            if (simulatedHorizontalVelocity.magnitude < maxSpeed)
                simulatedVelocity += -forward * speed;

            // Move the simulated position
            simulatedPosition += simulatedVelocity * timeStep;
            simulatedPosition.y = transform.position.y;
            pathPoints[i] = simulatedPosition;
        }

        lineRenderer.positionCount = pathSteps;
        lineRenderer.SetPositions(pathPoints);
        lineRenderer.enabled = true;

    }
    private void DrawForwardPath(Vector3 target)
    {
        Vector3 currentPosition = transform.position + (rb.transform.forward * 3.5f); // from the back of the car
        Quaternion rotation = transform.rotation;

        Vector3 flatTarget = new Vector3(target.x, transform.position.y, target.z);

        Vector3 horizontalVelocity, currentVelocity;
        horizontalVelocity = currentVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0;

        Vector3 lookDirection = flatTarget - transform.position;
        lookDirection.y = 0f;

        Vector3[] pathPoints = new Vector3[pathSteps];

        Vector3 simulatedPosition = currentPosition;
        Vector3 simulatedVelocity = currentVelocity;
        Vector3 simulatedHorizontalVelocity = horizontalVelocity;
        Quaternion simulatedRotation = rotation;

        for (int i = 0; i < pathSteps; i++)
        {
            // Apply FORWARD logic:
            //if (lookDirection.sqrMagnitude > 0.01f)
            {
                Vector3 forwardLookDirection = lookDirection.normalized;
                Quaternion targetRotation = Quaternion.LookRotation(forwardLookDirection);
                simulatedRotation = Quaternion.RotateTowards(simulatedRotation, targetRotation, 130f * timeStep);
            }

            Vector3 forward = simulatedRotation * Vector3.forward;
            Vector3 desiredVelocity = forward * simulatedHorizontalVelocity.magnitude / 2f;

            simulatedHorizontalVelocity = Vector3.RotateTowards(simulatedHorizontalVelocity, desiredVelocity, 2 * timeStep, float.MaxValue);

            simulatedVelocity = new Vector3(simulatedHorizontalVelocity.x, simulatedVelocity.y, simulatedHorizontalVelocity.z);

            if (simulatedHorizontalVelocity.magnitude < maxSpeed)
                simulatedVelocity += forward * speed;

            // Move the simulated position
            simulatedPosition += simulatedVelocity * timeStep;
            simulatedPosition.y = transform.position.y;
            pathPoints[i] = simulatedPosition;
        }

        lineRenderer.positionCount = pathSteps;
        lineRenderer.SetPositions(pathPoints);
        lineRenderer.enabled = true;
    }

    void FixedUpdate()
    {
        if (!IsGrounded)
            return;
        if (destination == null)
            return;
        if (passengers.Length<=0||passengers[0] == null)
            return;

        float detectionDistance = 5f;

        if(collider != null)
        {
            Vector3 objectSize = collider.bounds.size;
            Vector3 boxSize = new Vector3(objectSize.x/2, objectSize.y, detectionDistance); // match width & height
            Vector3 boxCenter = transform.position + Vector3.up * (objectSize.y * 0.5f) + transform.forward * (detectionDistance / 2f);
            Quaternion boxRotation = transform.rotation;
            IEnumerable<Collider> o = Physics.OverlapBox(boxCenter, boxSize * .5f, boxRotation,~LayerMask.GetMask("Ground")).Where(o => o.gameObject != gameObject);
            foreach (var u in o)
                Debug.Log(u.gameObject.name);
            if (IsCitizen && o.Count() > 0)
            {
                ApplyBrakes();
                return;
            }
        }
        
        Vector3 target = destination ?? Vector3.zero;

        // Calculate flat distance to target
        Vector3 flatTarget = new Vector3(target.x, transform.position.y, target.z);
        float distance = Vector3.Distance(transform.position, flatTarget);

        if (distance < 3f)
        {
            if (path != null)
            {
                Next();
            }
            else
            {
                arrived = true;
                ApplyBrakes();
                goingBackward = false;
            }
            return;
        }
        else
            arrived = false;

        Vector3 horizontalVelocity, currentVelocity;
        horizontalVelocity = currentVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0;

        Vector3 lookDirection = flatTarget - transform.position;
        lookDirection.y = 0f;

        if (goingBackward)
        {
            // Dar ré:
            if (lookDirection.sqrMagnitude > 0.01f)
            {
                Vector3 backwardLookDirection = -lookDirection;

                Quaternion targetRotation = Quaternion.LookRotation(backwardLookDirection);

                Quaternion smoothRotation = Quaternion.RotateTowards(rb.rotation, targetRotation, 130f * Time.fixedDeltaTime);
                rb.MoveRotation(smoothRotation);
            }

            Vector3 backwardVelocity = -rb.transform.forward * horizontalVelocity.magnitude / 2f;

            Vector3 newHorizontalVelocity = Vector3.RotateTowards(horizontalVelocity, backwardVelocity, 2 * Time.fixedDeltaTime, float.MaxValue);

            rb.linearVelocity = new Vector3(newHorizontalVelocity.x, currentVelocity.y, newHorizontalVelocity.z);

            if (newHorizontalVelocity.magnitude < maxSpeed)
                rb.linearVelocity += -rb.transform.forward * speed;
        }
        else
        {
            if (lookDirection.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(lookDirection);

                Quaternion smoothRotation = Quaternion.RotateTowards(rb.rotation, targetRotation, 130f * Time.fixedDeltaTime);
                rb.MoveRotation(smoothRotation);
            }

            Vector3 forwardVelocity = rb.transform.forward * horizontalVelocity.magnitude / 2;

            Vector3 newHorizontalVelocity = Vector3.RotateTowards(horizontalVelocity, forwardVelocity, 2 * Time.fixedDeltaTime, float.MaxValue);

            rb.linearVelocity = new Vector3(newHorizontalVelocity.x, currentVelocity.y, newHorizontalVelocity.z);
            if (newHorizontalVelocity.magnitude < maxSpeed)
                rb.linearVelocity += rb.transform.forward * speed;
        }
        
    }   
    void ApplyBrakes()
    {
        Vector3 currentVelocity = rb.linearVelocity;
        Vector3 horizontalVelocity = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
        Vector3 newHorizontalVelocity = Vector3.MoveTowards(horizontalVelocity, Vector3.zero, 20f * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector3(newHorizontalVelocity.x, currentVelocity.y, newHorizontalVelocity.z);
    }
    void Update()
    {
        if (Selected && playable)
        {
            if (Input.GetMouseButtonDown(1))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, LayerMask.GetMask("Ground")))
                {
                    Debug.Log("Ground clicked");
                    IsCitizen = false;
                    SetDestination(hit.point);
                }
            }

            if (Input.GetKeyDown(KeyCode.R))
                Backward = !Backward;

            Ray r = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(r, out RaycastHit h, Mathf.Infinity, LayerMask.GetMask("Ground")))
            {
                if (Backward)
                    DrawReversePath(h.point);
                else if (Input.GetKey(KeyCode.LeftAlt))
                    DrawForwardPath(h.point);
            }
        }

        if (!Playable.AnyAiming && Input.GetMouseButtonDown(0))
        {
            Debug.Log("MouseButtonDown0");
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Debug.Log($"Hit {hit.collider.gameObject.name}");
                if (hit.collider.gameObject == gameObject || hit.collider.transform.IsChildOf(transform))
                {
                    Selected = true;
                }
                else
                {
                    Selected = false;
                }
            }
            else
            {
                Selected = false;
            }
        }

        if (passengers.Length > 0 && passengers[0] != null)
        {
            if (DateTime.Now - lastCommand > TimeSpan.FromSeconds(15))
            {
                IsCitizen = true;
            }
        }
    }

    public void SetDestination(Vector3? point)
    {
        if (passengers.Length <= 0 || passengers[0] == null)
            return;
        arrived = false;
        if (point != null)
        {
            NavMeshPath navMeshPath = new NavMeshPath();
            NavMesh.CalculatePath(transform.position, point??Vector3.zero,NavMesh.AllAreas ,navMeshPath);
            path = navMeshPath.corners.ToList();
            Next();
        }
        else
            destination = point;

        goingBackward = Backward;
        Backward = false;
        if (goingBackward)
            Debug.Log("Backward");
        else
            Debug.Log("Forward");
    }

    void OnTriggerEnter(Collider collider)
    {
        if(rb.linearVelocity.magnitude > 5f)
        {

            int layer = collider.gameObject.layer;
            string layerName = LayerMask.LayerToName(layer);

            if (layer == LayerMask.NameToLayer("Character"))
            {
                var character = collider.gameObject;
                Debug.Log("Character " + character.name);

                var ragdoll = character.GetComponentInParent<RagdollPhysics>();
                if (ragdoll != null)
                {
                    ragdoll.Ragdoll();
                }
            }

        }
    }

    bool IsGroundLayer(GameObject obj)
    {
        // Replace "Ground" with your ground layer name or use layerMask checks
        return obj.layer == LayerMask.NameToLayer("Ground");
    }
    void OnCollisionEnter(Collision collision)
    {
        if (IsGroundLayer(collision.gameObject))
            IsGrounded = true;
    }

    void OnCollisionStay(Collision collision)
    {
        if (IsGroundLayer(collision.gameObject))
            IsGrounded = true;
    }

    void OnCollisionExit(Collision collision)
    {
        if (IsGroundLayer(collision.gameObject))
            IsGrounded = false;
    }

    public void Enter(GameObject obj,int pos)
    {
        if (pos >= passengers.Length)
            return;
        if (passengers[pos] != null)
            return;
        IsCitizen = obj.GetComponent<Playable>()?.IsCitizen ?? false;
        passengers[pos] = obj;
        obj.SetActive(false);
    }

}
