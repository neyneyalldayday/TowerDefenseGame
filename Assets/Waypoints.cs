using UnityEngine;

public class Waypoints : MonoBehaviour
{
    public static Transform[] waypoints;

   
   private void Awake()
   {
    // set the size of the waypoint to be the amount of children
    waypoints = new Transform[transform.childCount];

    // assign each of the child transforms in to the  array
    for (int i = 0; i < waypoints.Length; i++)
    {
        waypoints[i] = transform.GetChild(i);
    }
   }


   private void OnDrawGizmos()
   {
    //Loop through each child transform and draw a line to the next one
    for (int i = 0; i < transform.childCount - 1; i++)
    {
        Gizmos.DrawLine( transform.GetChild(i).position , transform.GetChild(i + 1).position );
    }

   }

  
}
