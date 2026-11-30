using UnityEngine;

public class RigidbodyEnabler : MonoBehaviour
{
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }


    public void IsEnabled(bool b)
    {
        if (!b)
            Destroy(rb);
        else
        {
            if(rb.Equals(null))
            rb = new Rigidbody();
        }
        

        
    }
}
