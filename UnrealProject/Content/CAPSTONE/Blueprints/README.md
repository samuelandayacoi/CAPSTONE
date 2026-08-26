# Blueprints - Port of Unity Managers

Create in Editor:

- BP_CAPSTONEGamemode (GameMode) -> Add UCAPSTONETimeManager, UCAPSTONEWeatherManager, UCAPSTONEPCSystem as Components. Tick calls TimeManager::Tick(DeltaSeconds), Weather roll at 6AM.

- BP_FirstPersonCharacter (Character) -> Based on FirstPerson Template (EnhancedInput). Add CharacterMovement 3.5 walk 5.5 sprint, gravity -9.81, Capsule 1.8, Camera 0,0.9 FOV75, WristWatch StaticMesh (cube) + WatchScreen emissive.

- BP_WorldBuilder (Actor) Construction Script: 
  Spawn Ground Plane 60x60 at 0,0,12 with M_Ground_Asphalt (PBR), Road H/V cubes, Sidewalks, HOME/SCHOOL/WORK/PCSHOP as StaticMesh (Megascans SM_xxx) at Unity coords *100 (UE cm), BusStop 500,0,500 with BP_BusStopInteract, HomeDesk  -2000,0,900 with PCSpawn + BP_PCInteract, Counter711 1400,0,1800 with Bell sphere + CustomerSpawn, Trees, DirectionalLight 50,-30, SkyAtmosphere, VolumetricCloud.

- BP_BusStopInteract (Actor) Box Collision trigger + BillBoard Sign + Destination SCHOOL transform, Interact calls TransportManager::TryTakeBus (50PHP 15m vs Walk 45m, flood 0.6x).

- BP_PCInteract, BP_CustomerInteract, BP_SchoolDoorInteract (Box trigger) -> AcademicManager::TryAttendClass (Lecture 10:30 Quiz vs Lab 13:00 480s <h1>).

- WBP_CasioHUD (UMG Widget) -> Canvas 1920x1080: TopBar 1920x44, Announcement 620x34 yellow, Casio Panel 240x100 (Time 10:24:37 green), Bus Panel 420x90, Controls 260x100. Bind to TimeManager GetTimeString, Weather OnCancellationAnnounced, Transport GetArrivalPrediction, PCSystem GetSpeedMultiplier.

Port logic directly from Unity C# - same values.

