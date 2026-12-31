using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DriftCar : MonoBehaviour
{
    [SerializeField] private float acceleration = 12f;
    [SerializeField] private float maxSpeed = 16f;
    [SerializeField] private float coastSlowdown = 3f;
    [SerializeField] private float turnSpeed = 105f;
    [SerializeField] private float sidewaysGrip = 2.5f;
    [SerializeField] private float skidThreshold = 2f;
    [SerializeField] private TrailRenderer leftTrail;
    [SerializeField] private TrailRenderer rightTrail;

    private Rigidbody carBody;

    private void Awake()
    {
        carBody = GetComponent<Rigidbody>();
        SetSkidMarks(false);
    }

    private void FixedUpdate()
    {
        float throttle = Input.GetAxisRaw("Vertical");
        float steering = Input.GetAxisRaw("Horizontal");
        float step = Time.fixedDeltaTime;

        Vector3 forward = carBody.rotation * Vector3.forward;
        Vector3 velocity = carBody.linearVelocity;

        // 1. Accelerate in the direction the car is facing.
        velocity += forward * (throttle * acceleration * step);

        // 2. Slow down when coasting and cap the top speed.
        if (Mathf.Approximately(throttle, 0f))
        {
            velocity = Vector3.MoveTowards(
                velocity, Vector3.zero, coastSlowdown * step);
        }

        velocity = Vector3.ClampMagnitude(velocity, maxSpeed);

        // 3. Steer while rolling and reverse the steering when backing up.
        float forwardSpeed = Vector3.Dot(velocity, forward);
        float steeringStrength = Mathf.Clamp(forwardSpeed / 4f, -1f, 1f);
        float turn = steering * turnSpeed * steeringStrength * step;
        Quaternion nextRotation =
            carBody.rotation * Quaternion.Euler(0f, turn, 0f);
        carBody.MoveRotation(nextRotation);

        // 4. Gradually remove sideways velocity so the car can slide.
        Vector3 right = nextRotation * Vector3.right;
        float sidewaysSpeed = Vector3.Dot(velocity, right);
        float grip = 1f - Mathf.Exp(-sidewaysGrip * step);
        carBody.linearVelocity = velocity - right * (sidewaysSpeed * grip);

        // 5. Leave marks while the car is sliding sideways.
        SetSkidMarks(Mathf.Abs(sidewaysSpeed) > skidThreshold);
    }

    private void SetSkidMarks(bool emitting)
    {
        if (leftTrail != null)
            leftTrail.emitting = emitting;

        if (rightTrail != null)
            rightTrail.emitting = emitting;
    }
}