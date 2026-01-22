using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;
using System.Threading.Tasks;
using System;
using System.Linq;

public class Playable : MonoBehaviour
{
    public bool playable = true;
    public static bool AnyAiming = false;
    public LineRenderer lineRenderer;
    private NavMeshAgent agent;
    private Outline outline;
    private RagdollPhysics ragdoll;
    private Animator animator;
    public GameObject hand;
    public GameObject bulletPrefab;
    public int bulletForce;
    private bool pickingUp;
    private GameObject pickUp = null;
    private GameObject gun = null;
    private Vector3? aim;
    private DateTime? shot;
    private Citizen citizen;
    private DateTime lastCommand;
    private GameObject car;

    private bool _isAiming;
    private bool _selected;
    private bool _isWalking;
    private bool _isShooting;

    public bool IsCitizen
    {
        get => citizen?.IsWalking??false;
        set {
            if (citizen == null)
                return;

            citizen.IsWalking = value;
            if(!value)
                lastCommand = DateTime.Now;
        }
    }
    private bool IsAiming
    {
        get => _isAiming;
        set
        {
            lineRenderer.enabled = value;
            _isAiming = value;
            if (value)
            {
                agent.ResetPath();
                agent.isStopped = true;
            }
            else agent.isStopped = false;
            AnyAiming = value;
        }
    }
    private bool IsShooting
    {
        get => _isShooting = animator.GetBool("IsShooting");
        set
        {
            if (value)
                shot = DateTime.Now;
            else
            {
                agent.isStopped = false;
            }

            if (_isShooting == value) return;
            _isShooting = value;
            animator.SetBool("IsShooting", value);
        }
    }
    private bool IsWalking {
        get {
            return _isWalking = animator.GetBool("IsWalking");
        }
        set {
            if (_isWalking == value) return;
            _isWalking = value;
            animator.SetBool("IsWalking", value);
        }
    }
    public bool Selected
    {
        get
        {
            return _selected;
        }
        set
        {
            outline.enabled = value;
            if (gun != null)
                gun.GetComponent<Outline>().enabled = value;
            if (!value)
            {
                IsAiming = false;
            }
            _selected = value;
        }
    }
    private void Start()
    {
        citizen = GetComponent<Citizen>();
        animator = GetComponentInChildren<Animator>();
        ragdoll = GetComponent<RagdollPhysics>();
        agent = GetComponent<NavMeshAgent>();
        outline = GetComponent<Outline>();
        outline.enabled = false;
        lineRenderer = GameObject.FindObjectsByType<LineRenderer>(FindObjectsSortMode.None).Where(o=>o.name=="Aim").FirstOrDefault();
        if (agent == null || outline == null)
        {
            Debug.LogWarning("No NavMeshAgent/Outline found on this GameObject!");
        }
    }
    public void OnPickUp()
    {
        if (pickUp is not null)
            pickUp.SetActive(false);
    }
    public void OnPickedUp()
    {
        pickingUp = false;
        agent.isStopped = false;
        if (pickUp != null && pickUp.CompareTag("Gun"))
        {
            gun = pickUp;
            pickUp = null;
            animator.SetBool("IsArmed", true);

        }
    }

    public void OnArmed()
    {
        Arm(true);
    }
    public void Arm(bool arm = true){
        if (gun == null)
            return;

        if (arm)
        {
            gun.GetComponent<Rigidbody>().isKinematic = true;
            gun.transform.SetParent(hand.transform);
            gun.transform.localPosition = new Vector3(0.1199f, 0.2482f, 0.0473f);
            gun.transform.localRotation = Quaternion.Euler(81.654f, -121.103f, -33.541f);
            Action activate = async () =>
            {
                await Task.Delay(200);
                gun.SetActive(true);
            };
            activate();
        }
        else
        {
            IsAiming = false;
            gun.GetComponent<Rigidbody>().isKinematic = false;
            gun.transform.SetParent(null);
            gun.GetComponent<Outline>().enabled = false;
            gun = null;
            animator.SetBool("IsArmed", false);
        }
    }
    void Aim()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        float t = (1.5f - ray.origin.y) / ray.direction.y;
        var pos = ray.origin + ray.direction * t;

        if (Physics.Raycast(ray,out RaycastHit hit,Mathf.Infinity,~LayerMask.GetMask("Selectable","Ground"), QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Character"))
                aim = new Vector3(
                    hit.collider.transform.position.x,
                    hit.point.y,
                    hit.collider.transform.position.z
                    );
            else
                aim = hit.point;

            if (Physics.Raycast(aim??Vector3.zero, Vector3.down, out RaycastHit groundHit, 2f, LayerMask.GetMask("Ground")))
            {
                lineRenderer.positionCount = 2;
                lineRenderer.SetPosition(0, aim ?? Vector3.zero);
                lineRenderer.SetPosition(1, groundHit.point);
                lineRenderer.enabled = true;
            }
            else
            {
                lineRenderer.enabled = false;
            };
        }
        else if (Physics.Raycast(pos, Vector3.down, out RaycastHit groundHit, 2f, LayerMask.GetMask("Ground")))
        {
            aim = pos;
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, pos);
            lineRenderer.SetPosition(1, groundHit.point);
            lineRenderer.enabled = true;
        }
        else
        {
            lineRenderer.enabled = false;
        }


    }
    public void OnShoot()
    {
        if (gun == null)
            return;
        Vector3 pos = transform.position + transform.forward; ;
        pos.y = 1.5f;
        var bullet = Instantiate(bulletPrefab, pos,Quaternion.identity);
        var rigidBody = bullet.GetComponent<Rigidbody>();
        Vector3 direction;
        if (aim != null)
            direction = ((aim ?? Vector3.zero) - pos).normalized;
        else
            direction = transform.forward;
        rigidBody.AddForce(direction*bulletForce);

    }
    public float life = 100;
    public void OnDamage(string name)
    {
        switch (name)
        {
            case "Head":
                life -= 75;
                break;
            case "Spine1":
                life -= 33;
                break;
            case "LeftArm":
            case "RightArm":
            case "Hips":
            case "LeftUpLeg":
            case "RightUpLeg":
                life -= 20;
                break;
            default:
                life -= 10;
                break;
        }

        if (life <= 0)
        {
            ragdoll.Ragdoll();
        }
    }
    void Update()
    {
        if(pickUp != null && !pickingUp)
        {
            float distance = Vector3.Distance(transform.position, pickUp.transform.position);
            if(distance < 1.5)
            {
                if (pickUp.activeInHierarchy)
                {
                    pickingUp = true;
                    agent.isStopped = true;
                    agent.ResetPath();
                    animator.SetTrigger("PickUp");
                }
            }
        }
        if (car != null && gameObject.activeInHierarchy)
        {
            float distance = Vector3.Distance(transform.position, car.transform.position);
            if (distance < 6)
            {
                var car = this.car.GetComponent<Car>();
                if (car.passengers.Length > 0 && car.passengers[0] == null)
                    car.Enter(gameObject,0);
            }
        }
        if (Selected && (!pickingUp) && playable)
        {
            if (Input.GetMouseButtonDown(1))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    if (hit.collider.CompareTag("Ground"))
                    {
                        IsCitizen = false;
                        agent.SetDestination(hit.point);
                        if (pickUp != null)
                        {
                            pickUp.GetComponent<Outline>().enabled = false;
                            pickUp = null;
                        }
                        IsAiming = false;
                        IsShooting = false;
                    }
                    else if (hit.collider.CompareTag("Gun") ||
                    (hit.collider.transform.parent != null && hit.collider.transform.parent.CompareTag("Gun")))
                    {
                        IsCitizen = false;
                        hit.collider.gameObject.GetComponent<Outline>().enabled = true;
                        agent.SetDestination(hit.point);
                        if (pickUp != null)
                        {
                            pickUp.GetComponent<Outline>().enabled = false;
                            pickUp = null;
                        }
                        pickUp = hit.collider.gameObject;
                        IsAiming = false;
                        IsShooting = false;
                    }
                    else if(hit.collider.CompareTag("Car"))
                    {
                        IsCitizen = false;
                        hit.collider.gameObject.GetComponent<Car>().Selected = true;
                        agent.SetDestination(hit.point);
                        if (pickUp != null)
                        {
                            pickUp.GetComponent<Outline>().enabled = false;
                            pickUp = null;
                        }
                        car = hit.collider.gameObject;
                        IsAiming = false;
                        IsShooting = false;
                    }
                }
            }
            if (Input.GetKeyDown(KeyCode.G)&&gun != null)
            {
                Arm(false);
            }
            
            if (Input.GetKeyDown(KeyCode.F))
            {
                IsCitizen = false;
                IsAiming = !IsAiming;
                IsShooting = false;
            }
            if (IsAiming)
            {
                Aim();
                if (Input.GetMouseButtonDown(0))
                {
                    if(aim != null)
                    {
                        if(shot!=null&&(DateTime.Now - shot).Value < TimeSpan.FromSeconds(0.5d))
                            IsAiming=false;

                        IsShooting = true;
                    }
                }
            }
            if (IsShooting)
            {
                if (Input.GetMouseButtonUp(0))
                {
                    if(IsAiming)
                        IsShooting=false;
                }
            }
            

            if(IsAiming || IsShooting || gun != null)
                IsCitizen = false;

        }

        if ((IsAiming || IsShooting) && gun != null)
        {
            if (aim != null)
            {
                Vector3 dir = aim.Value - transform.position;
                dir.y = 0;

                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dir), 200f * Time.deltaTime);
                animator.transform.localRotation = Quaternion.RotateTowards(animator.transform.localRotation, Quaternion.Euler(0, 23.656f + 19f, 0), 200f * Time.deltaTime);
            }
        }
        else if (gun != null)
        {
            animator.transform.localRotation = Quaternion.RotateTowards(animator.transform.localRotation, Quaternion.Euler(0, 23.656f, 0), 200f * Time.deltaTime);
        }
        else
        {
            animator.transform.localRotation = Quaternion.RotateTowards(animator.transform.localRotation, Quaternion.Euler(0, 0, 0), 200f * Time.deltaTime);
        }

        if ((!AnyAiming)&&Input.GetMouseButtonDown(0))
        {
            Debug.Log("MouseButtonDown0");
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Debug.Log($"Hit {hit.collider.gameObject.name}");
                if (hit.collider.gameObject == gameObject || hit.collider.transform.IsChildOf(transform))
                {
                    if (!Selected)
                    {
                        Selected = true;
                    }
                }
                else
                    Selected = false;
            }
            else
                Selected = false;
        }

        if (agent.velocity.magnitude > 0)
            IsWalking = true;
        else
            IsWalking = false;

        if (DateTime.Now - lastCommand > TimeSpan.FromSeconds(15))
            IsCitizen = true;

    }

}
