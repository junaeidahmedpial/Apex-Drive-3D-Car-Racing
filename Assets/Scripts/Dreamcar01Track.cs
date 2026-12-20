using System.Collections;
using UnityEngine;

public class Dreamcar01Track : MonoBehaviour
{
    [Header("Tracker & Waypoints")]
    public Transform marker;
    public Transform[] waypoints;

    [Header("Trigger Settings")]
    public string aiCarTag = "Dreamcar01";
    public float retriggerDelay = 1f;

    private int currentWaypointIndex = 0;
    private BoxCollider triggerCollider;

    void Awake()
    {
        if (marker == null)
        {
            marker = transform;
        }

        triggerCollider = GetComponent<BoxCollider>();
    }

    void Start()
    {
        MoveMarkerToCurrentWaypoint();
    }

    void Update()
    {
        MoveMarkerToCurrentWaypoint();
    }

    private void MoveMarkerToCurrentWaypoint()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Transform target = waypoints[currentWaypointIndex];
        if (target != null)
        {
            marker.position = target.position;
        }
    }

    private IEnumerator OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(aiCarTag)) yield break;

        if (triggerCollider != null)
        {
            triggerCollider.enabled = false;
        }

        currentWaypointIndex++;
        if (waypoints != null && currentWaypointIndex >= waypoints.Length)
        {
            currentWaypointIndex = 0;
        }

        yield return new WaitForSeconds(retriggerDelay);

        if (triggerCollider != null)
        {
            triggerCollider.enabled = true;
        }
    }
}