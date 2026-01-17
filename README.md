# RoachRace Waypoints

UI waypoint system for displaying world-space markers on canvas with icons and distance indicators.

## Features

- ✅ Display waypoints on canvas UI with custom icons
- ✅ Show distance in meters to each waypoint
- ✅ Automatic world-to-screen position conversion
- ✅ Offscreen indicators (waypoints clamp to screen edges when not visible)
- ✅ Dynamic runtime spawning/destruction support
- ✅ Automatic registration/unregistration

## Setup

### 1. Create WaypointUI Prefab

Create a UI prefab with the following hierarchy:

```
WaypointUI (GameObject with WaypointUI component)
├── Icon (Image)
├── DistanceText (TextMeshProUGUI)
└── LabelText (TextMeshProUGUI)
```

**Component setup:**
- Add `WaypointUI` component to root GameObject
- Assign references in inspector:
  - `Icon Image` → Icon child
  - `Distance Text` → DistanceText child
  - `Label Text` → LabelText child
- Configure settings:
  - `Show Offscreen Indicator` - Keep waypoints visible when offscreen
  - `Edge Buffer` - Distance from screen edge for offscreen indicators (default: 50)

### 2. Setup WaypointManager

1. Add `WaypointManager` component to a GameObject in your scene
2. Assign references:
   - `Waypoint Canvas` - The canvas where waypoint UI will be spawned
   - `Player Camera` - Camera used for world-to-screen conversion (auto-finds Main Camera if not set)
   - `Waypoint UI Prefab` - The prefab created in step 1

### 3. Create Waypoint Markers

Add `WaypointMarker` components to GameObjects in your scene to mark points of interest:

1. Create a GameObject at the desired world position
2. Add `WaypointMarker` component
3. Configure in inspector:
   - `Waypoint Label` - Text shown on UI (e.g., "Objective A")
   - `Waypoint Icon` - Sprite displayed on UI

**The marker will automatically register with the WaypointManager on Start and unregister on Destroy.**

## Usage

### Scene-Placed Waypoints

Simply place `WaypointMarker` components in your scene. They will automatically appear on the UI when the scene starts.

### Runtime-Spawned Waypoints

```csharp
using RoachRace.Waypoints;
using UnityEngine;

public class ObjectiveSpawner : MonoBehaviour
{
    [SerializeField] private Sprite objectiveIcon;
    
    public void SpawnObjective(Vector3 position)
    {
        // Create marker GameObject
        GameObject markerObj = new GameObject("Objective Marker");
        markerObj.transform.position = position;
        
        // Add marker component
        WaypointMarker marker = markerObj.AddComponent<WaypointMarker>();
        
        // Configure (optional - can also set in inspector if using prefabs)
        var waypoint = marker.Waypoint;
        waypoint.label = "Objective";
        waypoint.icon = objectiveIcon;
        
        // Marker automatically registers with WaypointManager in Start()
    }
    
    public void RemoveObjective(WaypointMarker marker)
    {
        // Automatically unregisters when destroyed
        Destroy(marker.gameObject);
    }
}
```

### Manual Registration (Advanced)

If you need manual control:

```csharp
using RoachRace.Waypoints;
using UnityEngine;

public class CustomWaypointController : MonoBehaviour
{
    public void RegisterMarker(WaypointMarker marker)
    {
        WaypointUI ui = WaypointManager.Instance.RegisterWaypoint(marker);
        // UI element created and tracking marker
    }
    
    public void UnregisterMarker(WaypointMarker marker)
    {
        WaypointManager.Instance.UnregisterWaypoint(marker);
        // UI element destroyed
    }
    
    public void ClearAll()
    {
        WaypointManager.Instance.ClearAllWaypoints();
        // All waypoint UIs removed
    }
}
```

## Components

### WaypointMarker

World-space component that marks a point of interest.

**Properties:**
- `Waypoint Label` - Display name
- `Waypoint Icon` - UI icon sprite

**Lifecycle:**
- `Start()` - Auto-registers with WaypointManager
- `OnDestroy()` - Auto-unregisters from WaypointManager

**Visualization:**
- Draws cyan gizmo sphere in Scene view for easy identification

### WaypointUI

Canvas UI element that displays waypoint information.

**Features:**
- Shows icon sprite
- Displays distance in meters (e.g., "45m")
- Updates position every frame to track world marker
- Handles offscreen clamping
- Automatically hides when behind camera (unless offscreen indicator enabled)

**Internal:**
- Initialized by WaypointManager
- Updates in `LateUpdate()` for smooth tracking

### WaypointManager

Singleton manager that coordinates waypoints and UI.

**Responsibilities:**
- Spawns WaypointUI instances for each marker
- Tracks active waypoint UIs
- Provides registration/unregistration API

**Singleton Access:**
```csharp
WaypointManager.Instance.RegisterWaypoint(marker);
```

## Architecture

```
┌─────────────────┐
│ WaypointMarker  │ (World-space, auto-registers)
│  - position     │
│  - label        │
│  - icon         │
└────────┬────────┘
         │
         │ registers with
         ▼
┌─────────────────┐
│ WaypointManager │ (Singleton, spawns UI)
└────────┬────────┘
         │
         │ creates
         ▼
┌─────────────────┐
│   WaypointUI    │ (Canvas UI, tracks marker)
│  - icon image   │
│  - distance text│
│  - label text   │
└─────────────────┘
```

## Dependencies

- `com.roachrace.data` - Waypoint data model
- `com.unity.ugui` - Unity UI system
- `com.unity.textmeshpro` - TextMeshPro for text rendering

## Tips

- Use different icon sprites to distinguish waypoint types (objectives, enemies, allies, etc.)
- Adjust `Edge Buffer` if offscreen indicators are too close to screen edges
- Waypoints update every frame - performance impact is minimal for <50 waypoints
- Use layers to control which camera sees waypoint markers (if needed)

## Troubleshooting

**Waypoints not appearing:**
- Ensure WaypointManager has canvas and prefab assigned
- Check that WaypointUI prefab has all required components
- Verify camera reference is correct

**Distance shows 0m:**
- Check that player camera is assigned
- Ensure marker is at different position than camera

**Offscreen indicators not working:**
- Enable `Show Offscreen Indicator` on WaypointUI prefab
- Adjust `Edge Buffer` value

**Waypoints not registering at runtime:**
- Ensure WaypointManager exists in scene before markers spawn
- Check console for warning messages
