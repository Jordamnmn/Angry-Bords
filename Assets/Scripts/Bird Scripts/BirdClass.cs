using UnityEngine;
using UnityEngine.InputSystem;

public abstract class BirdClass : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected Rigidbody2D rBody;
    protected Camera cam;

    [SerializeField]
    private int launchScale;

    protected virtual void Start()
    {
        rBody = GetComponent<Rigidbody2D>();
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void shoot()
    {
        UnityEngine.Vector3 diff = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue()) - transform.position;
        // Debug.Log("Mouse Position: " + Mouse.current.position.ReadValue());
        // Debug.Log("Diff: " + diff);
        if (rBody != null)
        {
            rBody.AddForce((UnityEngine.Vector2)diff * launchScale);
        }
    }

    public void useAbility()
    {

    }
    
    public void pointBird()
    {
        Vector2 diff = (Vector2)(cam.ScreenToWorldPoint(Mouse.current.position.ReadValue()) - transform.position);
        

        float angle = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }

    // public void LaunchBird(Vector3 direction)
    // {
    //     rBody.AddForce(direction - transform.position);
    // }
}
