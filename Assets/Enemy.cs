using UnityEngine;

public class Enemy : MonoBehaviour
{

    Transform targetTransform;
    int currentWaypointIndex = 0;

    [Range( 0, 10f )]    [SerializeField] float moveSpeed = 1f;

    [Range( 0.01f, .25f )]
    [SerializeField] float targetDistanceThreshold = .1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      targetTransform = Waypoints.waypoints[currentWaypointIndex]; 

    
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetTransform.position, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetTransform.position) < targetDistanceThreshold)
        {
            GetNextWaypoint();
        }
    }



    private void GetNextWaypoint()
    {
        if (currentWaypointIndex >= Waypoints.waypoints.Length - 1 )
        {
           // reached our target 
           Destroy(gameObject);
        }
        else
        {
            currentWaypointIndex++;
            targetTransform = Waypoints.waypoints[currentWaypointIndex];
        }
    }
}
