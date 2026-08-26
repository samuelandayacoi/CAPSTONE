# Scenes
At runtime, WorldBootstrap builds world procedurally, so Main.unity can be nearly empty.

To create Main.unity manually:
1. Unity Hub -> Open UnityProject
2. File -> New Scene -> Save as Assets/_Project/Scenes/Main.unity
3. Add empty GameObject "Bootstrap" -> add components:
   - WorldBootstrap.cs
   - GameInitializer.cs
   - TimeManager, WeatherManager, GameManager, TransportManager, AcademicManager, PCSystem, InventoryManager, WorkManager, UIManager, FadeManager
4. Add directional light (done by Bootstrap if missing)
5. Play

Pending: Editor will generate Library on first open.
