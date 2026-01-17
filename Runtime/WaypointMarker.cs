using UnityEngine;
using RoachRace.Data;

namespace RoachRace.Waypoints
{
    /// <summary>
    /// World-space marker for a waypoint - placed in scene to mark points of interest
    /// </summary>
    public class WaypointMarker : MonoBehaviour
    {
        [Header("Waypoint Data")]
        [SerializeField] private string waypointLabel = "Waypoint";
        [SerializeField] private Sprite waypointIcon;

        private Waypoint _waypoint;

        private void Start()
        {
            // Auto-register with manager when marker spawns
            if (WaypointManager.Instance != null)
            {
                WaypointManager.Instance.RegisterWaypoint(this);
            }
            else
            {
                Debug.LogWarning("[WaypointMarker] WaypointManager not found in scene!");
            }
        }

        private void OnDestroy()
        {
            // Auto-unregister when marker is destroyed
            if (WaypointManager.Instance != null)
            {
                WaypointManager.Instance.UnregisterWaypoint(this);
            }
        }

        /// <summary>
        /// Get the waypoint data associated with this marker
        /// </summary>
        public Waypoint Waypoint
        {
            get
            {
                if (_waypoint == null)
                {
                    _waypoint = new Waypoint(transform.position, waypointLabel, waypointIcon);
                }
                else
                {
                    // Update position in case marker has moved
                    _waypoint.position = transform.position;
                }
                return _waypoint;
            }
        }

        private void OnDrawGizmos()
        {
            // Visualize waypoint in scene view
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, 0.5f);
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 2f);
        }
    }
}
