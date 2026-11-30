using UnityEngine;

public class Thruster : MonoBehaviour
{
    [SerializeField] private float thrust = 1000f;
    [SerializeField] private KeyCode thrustKey;

    private Rigidbody rb;
    private Weldable weldable;

    private bool thrusting;

    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        weldable = gameObject.GetComponent<Weldable>();
    }
    private void FixedUpdate()
    {
        if (!thrusting) return;

        if (weldable == null) return;

        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();

            if (rb == null)
                rb = GetComponentInParent<Rigidbody>();
        }

        // Don't apply force if no Rigidbody exists
        if (rb == null)
        {
            Debug.LogWarning("Thruster: No Rigidbody found!");
            return;
        }
        
        /*
        var connections = weldable.GetAllConnectedRecursive();

        foreach (var connection in connections)
        {
            Rigidbody connectedRb = connection.GetComponent<Rigidbody>();

            if (connectedRb != null)
            {
                connectedRb.AddForceAtPosition(-transform.up * thrust,
                    transform.position,
                    ForceMode.Force);
            }
        }
        */

        rb.AddForce(-transform.up * thrust, ForceMode.Force);
    }

   

    // Update is called once per frame
    void Update()
    {
        thrusting = Input.GetKey(thrustKey);
    }
}
