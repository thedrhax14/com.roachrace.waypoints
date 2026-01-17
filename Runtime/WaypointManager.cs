using System.Collections.Generic;
using UnityEngine;

namespace RoachRace.Waypoints
{
    /// <summary>
    /// Manages all waypoints in the scene - spawns UI elements and tracks markers
    /// </summary>
    public class WaypointManager : MonoBehaviour
    {
        private static WaypointManager _instance;
        public static WaypointManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<WaypointManager>();
                }
                return _instance;
            }
        }

        [Header("References")]
        [SerializeField] private Canvas waypointCanvas;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private WaypointUI waypointUIPrefab;

        private List<WaypointUI> _activeWaypointUIs = new List<WaypointUI>();

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        private void Start()
        {
            // Auto-find camera if not set
            if (playerCamera == null)
                playerCamera = Camera.main;
        }

        /// <summary>
        /// Register a waypoint marker and create UI for it
        /// </summary>
        public WaypointUI RegisterWaypoint(WaypointMarker marker)
        {
            if (waypointUIPrefab == null)
            {
                Debug.LogWarning("[WaypointManager] WaypointUI prefab not set!");
                return null;
            }

            if (waypointCanvas == null)
            {
                Debug.LogWarning("[WaypointManager] Waypoint canvas not set!");
                return null;
            }

            // Spawn UI element
            WaypointUI waypointUI = Instantiate(waypointUIPrefab, waypointCanvas.transform);
            waypointUI.Initialize(marker, playerCamera, waypointCanvas);

            _activeWaypointUIs.Add(waypointUI);

            return waypointUI;
        }

        /// <summary>
        /// Unregister and destroy UI for a waypoint marker
        /// </summary>
        public void UnregisterWaypoint(WaypointMarker marker)
        {
            for (int i = _activeWaypointUIs.Count - 1; i >= 0; i--)
            {
                if (_activeWaypointUIs[i].TargetMarker == marker)
                {
                    Destroy(_activeWaypointUIs[i].gameObject);
                    _activeWaypointUIs.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// Clear all waypoint UIs
        /// </summary>
        public void ClearAllWaypoints()
        {
            foreach (var ui in _activeWaypointUIs)
            {
                if (ui != null)
                    Destroy(ui.gameObject);
            }
            _activeWaypointUIs.Clear();
        }

        private void OnDestroy()
        {
            ClearAllWaypoints();
        }
    }
}
