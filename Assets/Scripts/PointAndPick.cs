using UnityEngine;

public class PointAndPick : MonoBehaviour
{
    public OVRHand hand;
    public OVRSkeleton skeleton;
    public LayerMask surfaceMask;
    public LayerMask navFloorMask;
    public Transform agentTarget;

    public float rayDistance = 12f;
    public float aimPointFreshTime = 1.0f;
    public float aimSmoothing = 0.25f;
    private bool hasLastAimPoint = false;
    private Vector3 lastAimPoint;
    private Vector3 lastAimNormal;
    private float lastAimTime = -999f;

    private bool wasPinching = false;
    private float debugTimer = 0f;

    void Start()
    {
        Debug.Log("IMPORTANT: PointAndPick started.");
    }

    void Update()
    {
        debugTimer += Time.deltaTime;
        bool logNow = debugTimer >= 1f;
        if (logNow) debugTimer = 0f;

        if (hand == null || skeleton == null || agentTarget == null) return;
        if (!hand.IsTracked || hand.HandConfidence != OVRHand.TrackingConfidence.High) return;
        if (skeleton.Bones == null || skeleton.Bones.Count == 0) return;

        bool indexExtended = IndexExtended();
        bool pinching = hand.GetFingerIsPinching(OVRHand.HandFinger.Index);

        if (indexExtended)
        {
            UpdateAimPoint(logNow);
        }

        bool pinchStarted = pinching && !wasPinching;

        if (pinchStarted)
        {
            bool aimIsFresh = hasLastAimPoint && Time.time - lastAimTime <= aimPointFreshTime;

            if (aimIsFresh)
            {
                agentTarget.position = lastAimPoint;

                Debug.Log("IMPORTANT: PINCH SELECTED TARGET at: " + lastAimPoint);
            }
            else
            {
                Debug.Log("IMPORTANT: Pinch ignored because no fresh aim point.");
            }
        }

        wasPinching = pinching;
    }

    void UpdateAimPoint(bool logNow)
    {
        Transform pointer = hand.PointerPose;

        if (pointer == null)
        {
            if (logNow) Debug.Log("IMPORTANT: PointerPose missing.");
            return;
        }

        Ray ray = new Ray(pointer.position, pointer.forward);

       if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, surfaceMask))
{
    if (!hit.collider.gameObject.name.Contains("DigitalFloor"))
    {
        if (logNow)
            Debug.Log("IMPORTANT: Ignored non-floor hit: " + hit.collider.gameObject.name);
        return;
    }

    hasLastAimPoint = true;
    if (!hasLastAimPoint)
    lastAimPoint = hit.point;
    else
    lastAimPoint = Vector3.Lerp(lastAimPoint, hit.point, aimSmoothing);
    lastAimNormal = hit.normal;
    lastAimTime = Time.time;

    if (logNow)
        Debug.Log("IMPORTANT: Fresh FLOOR aim point saved at: " + lastAimPoint);
}
else
{
    if (logNow)
        Debug.Log("IMPORTANT: Ray did not hit Surface/NavFloor.");
}
    }

    bool IndexExtended()
    {
        Transform index1 = GetBone(OVRSkeleton.BoneId.Hand_Index1);
        Transform index2 = GetBone(OVRSkeleton.BoneId.Hand_Index2);
        Transform index3 = GetBone(OVRSkeleton.BoneId.Hand_Index3);
        Transform tip = GetBone(OVRSkeleton.BoneId.Hand_IndexTip);

        Vector3 v1 = (index2.position - index1.position).normalized;
        Vector3 v2 = (index3.position - index2.position).normalized;
        Vector3 v3 = (tip.position - index3.position).normalized;

        float dot12 = Vector3.Dot(v1, v2);
        float dot23 = Vector3.Dot(v2, v3);

        return dot12 > 0.70f && dot23 < -0.65f;
    }

    Transform GetBone(OVRSkeleton.BoneId id)
    {
        foreach (var bone in skeleton.Bones)
        {
            if (bone.Id == id)
                return bone.Transform;
        }

        Debug.LogError("Bone not found: " + id);
        return skeleton.Bones[0].Transform;
    }
}