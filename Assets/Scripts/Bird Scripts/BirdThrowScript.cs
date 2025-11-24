using UnityEngine;

public class BirdThrowScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private PlayerControl playerControls;

    [SerializeField]
    private GameObject bird;
    


    void Start()
    {
        playerControls = new PlayerControl();

    }

    // Update is called once per frame
    void Update()
    {

    }

    // private void OnLaunchBird(Vector3 mPos)
    // {
    //     bird.GetComponent<BirdClass>().LaunchBird(mPos);
    // }
}
