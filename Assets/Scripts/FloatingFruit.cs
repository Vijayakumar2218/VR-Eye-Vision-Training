using UnityEngine;

public class FloatingFruit : MonoBehaviour
{
    public float moveSpeed = 1f;
    public float rotateSpeed = 30f;
    public float boundaryX = 20f;
    public float boundaryY = 15f;

    private Rigidbody rb;
    private Vector3 rotationAxis;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();

        rb.useGravity = false;
        rb.mass = 1f;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // Add bouncy physics material and make triggers into solid colliders
        PhysicsMaterial bounceMat = new PhysicsMaterial("Bounce");
        bounceMat.bounciness = 1f;
        bounceMat.dynamicFriction = 0f;
        bounceMat.staticFriction = 0f;
        bounceMat.bounceCombine = PhysicsMaterialCombine.Maximum;
        bounceMat.frictionCombine = PhysicsMaterialCombine.Minimum;

        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = false;
            col.material = bounceMat;
        }

        // Disable child colliders (sliced halves) so only root sphere bounces
        foreach (Collider c in GetComponentsInChildren<Collider>())
        {
            if (c != col)
                c.enabled = false;
        }

        // Set initial velocity
        Vector3 dir = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0f).normalized;
        moveSpeed = Random.Range(1f, 3f);
        rb.linearVelocity = dir * moveSpeed;

        rotationAxis = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
        rotateSpeed = Random.Range(15f, 60f);
        rb.angularVelocity = rotationAxis * rotateSpeed * Mathf.Deg2Rad;
    }

    private void FixedUpdate()
    {
        // Keep fruits within bounds by reflecting velocity
        Vector3 pos = rb.position;
        Vector3 vel = rb.linearVelocity;

        if (pos.x > boundaryX && vel.x > 0) vel.x = -vel.x;
        if (pos.x < -boundaryX && vel.x < 0) vel.x = -vel.x;
        if (pos.y > boundaryY && vel.y > 0) vel.y = -vel.y;
        if (pos.y < -boundaryY && vel.y < 0) vel.y = -vel.y;

        // Lock Z axis
        vel.z = 0f;
        pos.z = transform.position.z;

        rb.linearVelocity = vel;
        rb.position = pos;

        // Maintain constant speed
        float currentSpeed = rb.linearVelocity.magnitude;
        if (currentSpeed > 0.1f && Mathf.Abs(currentSpeed - moveSpeed) > 0.5f)
            rb.linearVelocity = rb.linearVelocity.normalized * moveSpeed;
    }
}
