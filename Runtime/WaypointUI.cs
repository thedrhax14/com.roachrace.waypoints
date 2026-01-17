using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RoachRace.Data;

namespace RoachRace.Waypoints
{
    /// <summary>
    /// UI element on canvas that displays a waypoint with icon and distance
    /// </summary>
    public class WaypointUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI distanceText;
        [SerializeField] private TextMeshProUGUI labelText;

        [Header("Settings")]
        [SerializeField] private bool showOffscreenIndicator = true;
        [SerializeField] private float edgeBuffer = 50f;

        private WaypointMarker _targetMarker;
        private Camera _camera;
        private RectTransform _rectTransform;
        private Canvas _canvas;
        public Vector3 screenPos;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        /// <summary>
        /// Initialize this UI element to track a waypoint marker
        /// </summary>
        public void Initialize(WaypointMarker marker, Camera camera, Canvas canvas)
        {
            _targetMarker = marker;
            _camera = camera;
            _canvas = canvas;

            var waypoint = marker.Waypoint;

            // Set icon
            if (iconImage != null && waypoint.icon != null)
            {
                iconImage.sprite = waypoint.icon;
                iconImage.enabled = true;
            }

            // Set label
            if (labelText != null && !string.IsNullOrEmpty(waypoint.label))
            {
                labelText.text = waypoint.label;
            }
        }

        private void LateUpdate()
        {
            if (_targetMarker == null || _camera == null)
                return;

            UpdatePosition();
            UpdateDistance();
        }

        private void UpdatePosition()
        {
            Vector3 worldPos = _targetMarker.Waypoint.position;
            
            // Check if waypoint is behind camera
            Vector3 directionFromCamera = worldPos - _camera.transform.position;
            bool isBehindCamera = Vector3.Dot(directionFromCamera, _camera.transform.forward) < 0;
            
            screenPos = _camera.WorldToScreenPoint(worldPos);

            if (isBehindCamera)
            {
                // Flip the screen position when behind camera
                screenPos.x = Screen.width - screenPos.x;
                screenPos.y = Screen.height - screenPos.y;
            }

            // Calculate if position is off-screen (including behind camera cases)
            bool isOffScreen = screenPos.x < edgeBuffer || screenPos.x > Screen.width - edgeBuffer ||
                              screenPos.y < edgeBuffer || screenPos.y > Screen.height - edgeBuffer ||
                              isBehindCamera;

            if (isOffScreen)
            {
                // Get direction from screen center to waypoint position
                Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
                Vector2 direction = new Vector2(screenPos.x - screenCenter.x, screenPos.y - screenCenter.y).normalized;

                // Calculate intersection with screen edges
                float maxX = (Screen.width / 2f) - edgeBuffer;
                float maxY = (Screen.height / 2f) - edgeBuffer;

                // Find which edge is hit first
                float scaleX = Mathf.Abs(direction.x) > 0.01f ? maxX / Mathf.Abs(direction.x) : float.MaxValue;
                float scaleY = Mathf.Abs(direction.y) > 0.01f ? maxY / Mathf.Abs(direction.y) : float.MaxValue;
                float scale = Mathf.Min(scaleX, scaleY);

                // Position at edge
                screenPos.x = screenCenter.x + direction.x * scale;
                screenPos.y = screenCenter.y + direction.y * scale;
            }
            
            transform.position = screenPos;
        }

        private void UpdateDistance()
        {
            if (distanceText == null || _camera == null)
                return;

            float distance = Vector3.Distance(_camera.transform.position, _targetMarker.Waypoint.position);
            distanceText.text = $"{Mathf.RoundToInt(distance)}m";
        }

        /// <summary>
        /// Get the waypoint marker this UI is tracking
        /// </summary>
        public WaypointMarker TargetMarker => _targetMarker;
    }
}
