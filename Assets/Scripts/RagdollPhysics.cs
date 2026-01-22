using System;
using UnityEngine;
using UnityEngine.AI;

public class RagdollPhysics : MonoBehaviour
{
    private DateTime? lastRagdoll;
    public bool IsRagdoll;
    private bool wasRagdoll;
    private Collider collider;
    private GameObject
        Hips,
        LeftHips,
        LeftLeg,
        RightHips,
        RightLeg,
        LeftArm,
        LeftForeArm,
        RightArm,
        RightForeArm,
        MidSpine,
        Head;
    private NavMeshAgent agent;
    private Animator animator;
    private Playable playable;

    void Start()
    {
        Hips = transform.Find("Female 1/Female/Hips").gameObject;
        LeftHips = transform.Find("Female 1/Female/Hips/LeftUpLeg").gameObject;
        LeftLeg = transform.Find("Female 1/Female/Hips/LeftUpLeg/LeftLeg").gameObject;
        RightHips = transform.Find("Female 1/Female/Hips/RightUpLeg").gameObject;
        RightLeg = transform.Find("Female 1/Female/Hips/RightUpLeg/RightLeg").gameObject;
        LeftArm = transform.Find("Female 1/Female/Hips/Spine/Spine1/Spine2/LeftShoulder/LeftArm").gameObject;
        LeftForeArm = transform.Find("Female 1/Female/Hips/Spine/Spine1/Spine2/LeftShoulder/LeftArm/LeftForeArm").gameObject;
        RightArm = transform.Find("Female 1/Female/Hips/Spine/Spine1/Spine2/RightShoulder/RightArm").gameObject;
        RightForeArm = transform.Find("Female 1/Female/Hips/Spine/Spine1/Spine2/RightShoulder/RightArm/RightForeArm").gameObject;
        MidSpine = transform.Find("Female 1/Female/Hips/Spine/Spine1").gameObject;
        Head = transform.Find("Female 1/Female/Hips/Spine/Spine1/Spine2/Neck/Head").gameObject;

        animator = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();
        playable = GetComponent<Playable>();
        collider = GetComponentInChildren<Collider>();

        SetRagdoll();
    }

    void Update()
    {
        if(IsRagdoll != wasRagdoll)
        {
            SetRagdoll();
        }
        if (playable.life > 0 && DateTime.Now - lastRagdoll > TimeSpan.FromSeconds(3))
        {
            IsRagdoll = false;
            lastRagdoll = null;
        }
    }

    private void SetRagdoll()
    {
        if (!wasRagdoll && IsRagdoll)
            lastRagdoll = DateTime.Now;

        if (wasRagdoll && !IsRagdoll)
        {
            var pos = Hips.transform.position;
            pos.y = transform.position.y;
            transform.position = pos;
            animator.Play("Idle", 0, 0f);
        }
        wasRagdoll = IsRagdoll;
        agent.enabled = !IsRagdoll;
        animator.enabled = !IsRagdoll;
        collider.enabled = !IsRagdoll;


        Hips.GetComponent<Rigidbody>().isKinematic = !IsRagdoll;
        LeftHips.GetComponent<Rigidbody>().isKinematic = !IsRagdoll;
        LeftLeg.GetComponent<Rigidbody>().isKinematic = !IsRagdoll;
        RightHips.GetComponent<Rigidbody>().isKinematic = !IsRagdoll;
        RightLeg.GetComponent<Rigidbody>().isKinematic = !IsRagdoll;
        LeftArm.GetComponent<Rigidbody>().isKinematic = !IsRagdoll;
        LeftForeArm.GetComponent<Rigidbody>().isKinematic = !IsRagdoll;
        RightArm.GetComponent<Rigidbody>().isKinematic = !IsRagdoll;
        RightForeArm.GetComponent<Rigidbody>().isKinematic = !IsRagdoll;
        MidSpine.GetComponent<Rigidbody>().isKinematic = !IsRagdoll;
        Head.GetComponent<Rigidbody>().isKinematic = !IsRagdoll;

        if (IsRagdoll)
            playable.Arm(false);
    }
    public void Ragdoll()
    {
        IsRagdoll = true;
        SetRagdoll();
    }

    
}
