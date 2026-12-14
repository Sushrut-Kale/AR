# Architecture

One Museum scene owns the visitor session. Its serialized root carries MuseumApp. Startup creates the gallery camera, directional light, event system, overlay and scanner service. Home and the collection can run before an AR camera exists. Unity creates the AR camera after the visitor chooses Scan and grants permission. The original SampleScene has no MuseAR bootstrap.

## System

```mermaid
flowchart LR
    Catalog[ExhibitData assets] --> App[MuseumApp]
    App --> UI[MuseumLayout and action prefab]
    App --> Scanner[MuseumScanner]
    Scanner --> Vuforia[ObserverFactory and image observers]
    Vuforia -->|target status| Scanner
    Scanner --> View[ExhibitView]
    App -->|standalone viewer| View
    Gestures[VisitorGestures] -->|selected pivot only| View
    App --> Progress[Device PlayerPrefs]
```

Small catalog records are loaded together. Model resource keys let the viewer load FBXs independently. A direct prefab reference from every catalog record would also retain those model dependencies during browsing. Streaming assets keep the original target descriptors beside their binary databases. Sample-only fantasy prefabs stay outside the museum scene.

## Visitor flow

```mermaid
flowchart TD
    Splash --> Home
    Home --> Scan
    Home --> Collection
    Home --> Passport
    Home --> Settings
    Scan -->|found| AR[AR exhibit]
    Scan -->|permission or device error| Collection
    AR --> Inspection
    AR --> Info
    Collection --> Info
    Info --> Quiz
    Info --> Inspection
    Inspection -->|return to AR| Scan
```

The scanner and gallery share data and interaction code. Gallery inspection creates a normalized instance in an orthographic camera frame and pauses the camera session. A visitor can reopen the scanner from inspection. Exhibit information retains the exhibit that opened it even when a different marker comes into view.

## Tracking lifecycle

```mermaid
flowchart TD
    Begin[Camera permission and SDK startup] --> Register[Register catalog database and target pairs]
    Register --> Tracking[Observe target status]
    Tracking -->|TRACKED| Visible[Create or reveal one child pivot]
    Visible -->|loss| Grace[350 ms grace period]
    Grace -->|recovered| Visible
    Grace -->|still missing| Hidden[Hide model and disable selection]
    Hidden -->|within 8 s| Visible
    Hidden -->|sustained loss| Release[Release model instance]
    Release --> Tracking
```

An entry owns its observation callbacks, delayed loss task and view. Closing the scanner unsubscribes events, stops pending work and releases observers. Curators can adjust simultaneous targets in the local configuration and tracked template. The current value is two. Physical card width and model coverage have different roles.

## Model interaction

```mermaid
flowchart LR
    Touch --> UI{Began over UI?}
    UI -->|yes| Ignore[Consume gesture]
    UI -->|no| Pick[Raycast visible colliders]
    Pick --> Lock{Selection allowed?}
    Lock -->|yes| Pivot[Selected ModelPivot]
    Pivot --> Rotate[One finger yaw and clamped pitch]
    Pivot --> Translate[Two finger centroid pan]
    Pivot --> Scale[Pinch distance ratio]
    Reset --> Pivot
```

The observed target owns pose. TrackingAnchor sets the exhibit size relative to target width. ModelPivot carries the collider and visitor transform. The model is scaled and recentered from renderer bounds before parenting under a rotated observer. Reset restores the initial pivot position, quaternion and unit scale. Pan is bounded, zoom is clamped and the observer transform is never a gesture destination.

## Proposed guide integration

```mermaid
flowchart LR
    Exhibit[Exhibit ID and question] -.-> Client[Future guide client]
    Client -.-> Service[Backend request validation]
    Service -.-> Retrieve[Retrieve reviewed exhibit passages]
    Retrieve -.-> Provider[Local demo or server-side LLM]
    Provider -.-> Reply[Answer with source references]
    Client -.-> Offline[Offline exhibit label]
```

Dotted edges describe a later phase. The current app reads exhibit labels and quiz explanations directly from the catalog. It sends no guide questions to a server.

