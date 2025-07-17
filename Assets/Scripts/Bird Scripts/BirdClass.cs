using UnityEngine;

public abstract class BirdClass : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody2D rBody;
    void Start()
    {
        rBody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void LaunchBird(Vector3 direction)
    {
        rBody.AddForce(direction - transform.position);
    }
}
