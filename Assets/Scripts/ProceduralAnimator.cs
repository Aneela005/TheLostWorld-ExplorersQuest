using UnityEngine;

/// <summary>
/// Procedural idle, walking, running, jumping, and 8-legged spider gait animator.
/// Drives articulated limb pivots constructed by CharacterFactory without needing Animator clips.
/// </summary>
public class ProceduralAnimator : MonoBehaviour
{
    public enum RigType
    {
        Humanoid,
        Spider
    }

    public RigType rigType = RigType.Humanoid;

    [Header("Humanoid Pivots")]
    public Transform visualRoot;
    public Transform torso;
    public Transform head;
    public Transform leftArm;
    public Transform rightArm;
    public Transform leftForearm;
    public Transform rightForearm;
    public Transform leftLeg;
    public Transform rightLeg;
    public Transform leftKnee;
    public Transform rightKnee;

    [Header("Spider Pivots")]
    public Transform spiderBody;
    public Transform[] spiderLegHips = new Transform[8];
    public Transform[] spiderLegKnees = new Transform[8];

    [Header("Tuning")]
    public float maxWalkSpeed = 6f;
    public float strideFrequency = 2.1f;
    public float legSwingAngle = 42f;
    public float armSwingAngle = 36f;

    private CharacterController charController;
    private Vector3 lastPosition;
    private float smoothedSpeed;
    private float cyclePhase;
    private float idlePhase;
    private Vector3 visualRootBaseLocalPos;
    private Vector3 spiderBodyBaseLocalPos;
    private float[] spiderHipBaseY;

    void Start()
    {
        charController = GetComponent<CharacterController>();
        lastPosition = transform.position;
        idlePhase = Random.Range(0f, Mathf.PI * 2f);

        if (visualRoot != null)
            visualRootBaseLocalPos = visualRoot.localPosition;
        if (spiderBody != null)
            spiderBodyBaseLocalPos = spiderBody.localPosition;

        if (spiderLegHips != null && spiderLegHips.Length > 0)
        {
            spiderHipBaseY = new float[spiderLegHips.Length];
            for (int i = 0; i < spiderLegHips.Length; i++)
            {
                if (spiderLegHips[i] != null)
                    spiderHipBaseY[i] = spiderLegHips[i].localEulerAngles.y;
            }
        }
    }

    void LateUpdate()
    {
        if (Time.timeScale == 0f || Time.deltaTime <= 0.00001f)
            return;

        Vector3 delta = transform.position - lastPosition;
        delta.y = 0f;
        float instantSpeed = delta.magnitude / Time.deltaTime;
        lastPosition = transform.position;

        smoothedSpeed = Mathf.Lerp(smoothedSpeed, instantSpeed, Mathf.Clamp01(Time.deltaTime * 12f));
        idlePhase += Time.deltaTime;

        if (rigType == RigType.Humanoid)
            AnimateHumanoid();
        else
            AnimateSpider();
    }

    private void AnimateHumanoid()
    {
        float speedNorm = Mathf.Clamp01(smoothedSpeed / Mathf.Max(0.1f, maxWalkSpeed));
        bool isGrounded = charController == null || charController.isGrounded;

        if (!isGrounded)
        {
            // Jump / airborne pose
            LerpLocalEuler(leftLeg, new Vector3(-28f, 0f, 0f), 10f);
            LerpLocalEuler(rightLeg, new Vector3(18f, 0f, 0f), 10f);
            LerpLocalEuler(leftKnee, new Vector3(42f, 0f, 0f), 10f);
            LerpLocalEuler(rightKnee, new Vector3(18f, 0f, 0f), 10f);
            LerpLocalEuler(leftArm, new Vector3(-35f, 0f, -22f), 10f);
            LerpLocalEuler(rightArm, new Vector3(-35f, 0f, 22f), 10f);
            LerpLocalEuler(leftForearm, new Vector3(-35f, 0f, 0f), 10f);
            LerpLocalEuler(rightForearm, new Vector3(-35f, 0f, 0f), 10f);
            LerpLocalEuler(torso, new Vector3(8f, 0f, 0f), 10f);
            return;
        }

        if (speedNorm > 0.05f)
        {
            cyclePhase += Time.deltaTime * smoothedSpeed * strideFrequency;
        }

        float sin = Mathf.Sin(cyclePhase);
        float cos = Mathf.Cos(cyclePhase);
        float breathe = Mathf.Sin(idlePhase * 2.2f);

        // Blend idle & stride smoothly
        float legAngleL = sin * legSwingAngle * speedNorm;
        float legAngleR = -sin * legSwingAngle * speedNorm;

        // Knee bends more when swinging forward/upward
        float kneeL = Mathf.Max(0f, -cos) * 48f * speedNorm + 6f * (1f - speedNorm);
        float kneeR = Mathf.Max(0f, cos) * 48f * speedNorm + 6f * (1f - speedNorm);

        // Opposite arm swings forward
        float armAngleL = -sin * armSwingAngle * speedNorm + breathe * 2.5f * (1f - speedNorm);
        float armAngleR = sin * armSwingAngle * speedNorm - breathe * 2.5f * (1f - speedNorm);
        float elbowL = -16f - Mathf.Max(0f, sin) * 28f * speedNorm;
        float elbowR = -16f - Mathf.Max(0f, -sin) * 28f * speedNorm;

        SetLocalEuler(leftLeg, new Vector3(legAngleL, 0f, 0f));
        SetLocalEuler(rightLeg, new Vector3(legAngleR, 0f, 0f));
        SetLocalEuler(leftKnee, new Vector3(kneeL, 0f, 0f));
        SetLocalEuler(rightKnee, new Vector3(kneeR, 0f, 0f));

        SetLocalEuler(leftArm, new Vector3(armAngleL, 0f, -5f - speedNorm * 4f));
        SetLocalEuler(rightArm, new Vector3(armAngleR, 0f, 5f + speedNorm * 4f));
        SetLocalEuler(leftForearm, new Vector3(elbowL, 0f, 0f));
        SetLocalEuler(rightForearm, new Vector3(elbowR, 0f, 0f));

        if (torso != null)
        {
            float forwardLean = speedNorm * 10f + breathe * 1.2f * (1f - speedNorm);
            float torsoTwist = sin * 7f * speedNorm;
            torso.localRotation = Quaternion.Euler(forwardLean, torsoTwist, 0f);
        }

        if (head != null)
        {
            float headLookYaw = Mathf.Sin(idlePhase * 0.9f) * 8f * (1f - speedNorm);
            float headPitch = -speedNorm * 5f + breathe * 1.5f;
            head.localRotation = Quaternion.Euler(headPitch, headLookYaw, 0f);
        }

        if (visualRoot != null)
        {
            float strideBob = Mathf.Abs(sin) * 0.065f * speedNorm;
            float idleBob = breathe * 0.012f * (1f - speedNorm);
            visualRoot.localPosition = visualRootBaseLocalPos + new Vector3(0f, strideBob + idleBob, 0f);
        }
    }

    private void AnimateSpider()
    {
        float speedNorm = Mathf.Clamp01(smoothedSpeed / 4.2f);
        if (speedNorm > 0.04f)
            cyclePhase += Time.deltaTime * (5.5f + smoothedSpeed * 2.8f);

        float idlePulse = Mathf.Sin(idlePhase * 3.2f);

        if (spiderBody != null)
        {
            float bob = (Mathf.Sin(cyclePhase * 2f) * 0.035f * speedNorm) + (idlePulse * 0.018f * (1f - speedNorm));
            float pitch = Mathf.Sin(cyclePhase) * 4f * speedNorm;
            spiderBody.localPosition = spiderBodyBaseLocalPos + new Vector3(0f, bob, 0f);
            spiderBody.localRotation = Quaternion.Euler(pitch, 0f, Mathf.Cos(cyclePhase) * 3f * speedNorm);
        }

        if (spiderLegHips == null) return;

        for (int i = 0; i < spiderLegHips.Length; i++)
        {
            Transform hip = spiderLegHips[i];
            if (hip == null) continue;

            // Indices 0..3 = Left legs (front to back), 4..7 = Right legs (front to back)
            bool isRight = i >= 4;
            int sideIdx = isRight ? (i - 4) : i;
            // Alternating tetrapod gait
            float gaitOffset = ((sideIdx % 2 == 0) ^ isRight) ? 0f : Mathf.PI;
            float phase = cyclePhase + gaitOffset + sideIdx * 0.35f;

            float swing = Mathf.Sin(phase) * 19f * speedNorm + Mathf.Sin(idlePhase * 2.5f + i) * 2.2f * (1f - speedNorm);
            float lift = Mathf.Max(0f, Mathf.Cos(phase)) * 22f * speedNorm;

            float baseY = (spiderHipBaseY != null && i < spiderHipBaseY.Length) ? spiderHipBaseY[i] : hip.localEulerAngles.y;
            float zRoll = isRight ? (8f + lift) : (-8f - lift);
            hip.localRotation = Quaternion.Euler(0f, baseY + (isRight ? -swing : swing), zRoll);

            if (spiderLegKnees != null && i < spiderLegKnees.Length && spiderLegKnees[i] != null)
            {
                float kneeFlex = isRight ? (-18f - lift * 0.6f) : (18f + lift * 0.6f);
                spiderLegKnees[i].localRotation = Quaternion.Euler(0f, 0f, kneeFlex);
            }
        }
    }

    private static void SetLocalEuler(Transform t, Vector3 euler)
    {
        if (t != null) t.localRotation = Quaternion.Euler(euler);
    }

    private static void LerpLocalEuler(Transform t, Vector3 euler, float speed)
    {
        if (t != null)
            t.localRotation = Quaternion.Slerp(t.localRotation, Quaternion.Euler(euler), Mathf.Clamp01(Time.deltaTime * speed));
    }
}
