using UnityEngine;
using TMPro;

public class RockInteract : MonoBehaviour
{
    public Transform holdPoint;
    public TextMeshProUGUI pickupText;
    
    [Tooltip("Throw effort determines the physical impulse applied. Heavier rocks will travel slower.")]
    public float throwEffort = 15f;

    private bool canPickUp = false;
    private bool isHeld = false;
    private Rigidbody rb;

    // Static variable to prevent picking up multiple rocks at the same time
    private static bool isHoldingAnyRock = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Setting continuous dynamic prevents the rock from moving so fast that it clips through the ground
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        // Automatically fix the most common issue: missing a solid physical collider
        Collider[] colliders = GetComponents<Collider>();
        bool hasSolidCollider = false;
        foreach (Collider c in colliders)
        {
            if (!c.isTrigger)
            {
                hasSolidCollider = true;
                break;
            }
        }

        if (!hasSolidCollider)
        {
            Debug.LogWarning("RockInteract on " + gameObject.name + " was missing a solid collider! Automatically adding a SphereCollider to stop it from sinking.");
            SphereCollider solidCollider = gameObject.AddComponent<SphereCollider>();
            solidCollider.isTrigger = false;
        }

        // Make the rocks bounce! If we don't do this, they just thud and stick to surfaces.
        foreach (Collider c in GetComponents<Collider>())
        {
            if (!c.isTrigger)
            {
                PhysicsMaterial bouncyRockMat = new PhysicsMaterial("BouncyRock");
                bouncyRockMat.bounciness = 0.5f; // Gives it a nice solid bounce
                bouncyRockMat.dynamicFriction = 0.3f; // Lower friction so it slides/rolls off roofs
                bouncyRockMat.staticFriction = 0.3f;
                bouncyRockMat.bounceCombine = PhysicsMaterialCombine.Maximum; // Ensure it bounces against everything
                c.material = bouncyRockMat;
            }
        }

        if (pickupText != null)
        {
            pickupText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // Pick up the rock if player is near, 'G' is pressed, and player isn't already holding a rock
        if (canPickUp && !isHeld && !isHoldingAnyRock && Input.GetKeyDown(KeyCode.G))
        {
            PickupObject();
        }

        // Throw the rock if 'T' is pressed and this specific rock is held
        if (isHeld && Input.GetKeyDown(KeyCode.T))
        {
            ThrowObject();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Mobile")) // PLAYER
        {
            canPickUp = true;
            // Only show text if we are not already holding a rock
            if (!isHoldingAnyRock && pickupText != null)
            {
                pickupText.text = "Press G to grab the rock";
                pickupText.gameObject.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Mobile"))
        {
            canPickUp = false;
            if (pickupText != null && !isHeld)
            {
                pickupText.gameObject.SetActive(false);
            }
        }
    }

    void PickupObject()
    {
        isHeld = true;
        isHoldingAnyRock = true;
        canPickUp = false;

        if (pickupText != null)
        {
            pickupText.gameObject.SetActive(false);
        }

        rb.useGravity = false;
        rb.isKinematic = true; // Prevents physics collisions while holding
        rb.linearVelocity = Vector3.zero; // Note: linearVelocity is Unity 6+, velocity is for Unity 2019
        rb.angularVelocity = Vector3.zero;

        transform.SetParent(holdPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    void ThrowObject()
    {
        isHeld = false;
        isHoldingAnyRock = false;

        transform.SetParent(null);
        
        rb.isKinematic = false;
        rb.useGravity = true;

        if (Camera.main != null)
        {
            // Calculate a realistic throw direction (slightly upwards)
            Vector3 throwDirection = Camera.main.transform.forward + (Vector3.up * 0.15f);
            
            // Physics math: Velocity = Impulse / Mass.
            // By doing this, larger (more massive) rocks will automatically travel slower and fall shorter distances!
            float actualSpeed = throwEffort / rb.mass;
            rb.linearVelocity = throwDirection.normalized * actualSpeed;
            
            // Add a realistic amount of rotational spin (radians per second)
            rb.angularVelocity = new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 5f), Random.Range(-5f, 5f));
        }
    }
}