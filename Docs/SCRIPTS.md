Script Documentation
Source: C# files, script `.meta` GUIDs, serialized Unity scenes and prefabs in the repository. This is a static source review, not a Unity runtime test.
Project-specific scripts
Script (under Assets)	GameObject / attachment	Purpose
`Editor/AddManagers.cs`	None; editor-only menu tool	Adds GameplayManager and GamePolishManager to levels via an editor menu.
`Editor/LevelBuilder.cs`	None; editor-only menu tool	Generates level scenes, puzzle objects, player, UI and managers in the editor.
`Editor/LevelPolish.cs`	None; editor-only menu tool	Styles level materials and lighting in the editor.
`Scripts/Player/GamePolishManager.cs`	GameManagers, unresolved serialized object (test scene)	Displays controls and level hints; toggles instructions with I and cycles hints with H.
`Scripts/Player/GameplayManager.cs`	GameManagers, unresolved serialized object (test scene)	Applies mouse sensitivity and volume settings and displays gameplay feedback.
`Scripts/Player/PlayerInteraction.cs`	unresolved serialized object (test scene); no direct attachment found in Levels 01–03	Uses a camera raycast and F to pick up/drop Movable rigidbodies; requires a hold point.
`Scripts/Puzzle/DoorController.cs`	ExitDoor	Checks all assigned receivers, plates and switches, and moves the door up when satisfied.
`Scripts/Puzzle/ExitTrigger.cs`	ExitZone	Detects the Player entering the exit trigger and signals level completion.
`Scripts/Puzzle/LevelManager.cs`	LevelManager	Manages level completion, next scene, restart and return to main menu.
`Scripts/Puzzle/LightBeam.cs`	LightSource, LightSource_B, LightSource_A	Uses raycasts and mirror reflections to draw light beams and notify receivers.
`Scripts/Puzzle/LightReceiver.cs`	LightReceiver_01, Receiver, unresolved serialized object (test scene)	Tracks beam hits and updates lit state and visual appearance.
`Scripts/Puzzle/MirrorRotator.cs`	Mirror_1, Mirror_2, Mirror_B, Mirror_A, unresolved serialized object (test scene)	Rotates nearby mirrors using Q/E and displays interaction prompts.
`Scripts/Puzzle/MirrorSurface.cs`	Mirror_01, Glass	Marker component identifying reflective collider surfaces.
`Scripts/Puzzle/PressurePlate.cs`	PressurePlate_01, unresolved serialized object (test scene)	Tracks colliders inside a trigger and updates pressed state and color.
`Scripts/Puzzle/SimplePlayer.cs`	Player	Handles movement, sprinting, jumping, mouse look and cursor locking.
`Scripts/Puzzle/SwitchController.cs`	Switch, Switch_01	Toggles a nearby switch with E and changes its color from red to green or back.
`Scripts/Puzzle/UIManager.cs`	UIManager (GameUI prefab)	Manages pause, resume, victory, restart, next level and main menu UI.
`Scripts/UI/MainMenuController.cs`	MenuController	Loads the first level and handles quitting.
Gameplay flow
Level 1: align the mirror so the beam hits the receiver; the exit door opens when its configured condition is met.
Level 2: align mirrors through the divider gap and activate the switch using E.
Level 3: align both light paths with their receivers and activate the switch using E.
The ExitZone trigger signals completion when the player enters it.
Pickup/drop logic is present in PlayerInteraction.cs, but no direct attachment was found in the three gameplay levels.
Bundled TextMesh Pro example scripts
These 34 scripts belong to the imported TextMesh Pro Examples & Extras content, not the custom LUMEN gameplay. Attachments below are direct serialized references; unresolved or missing references are not guessed.
Script	Example GameObject(s)	Purpose
`Benchmark01.cs`	No direct serialized attachment found	Text rendering benchmark example
`Benchmark01_UGUI.cs`	No direct serialized attachment found	Text rendering benchmark example
`Benchmark02.cs`	Benchmark (Shader Perf)	Text rendering benchmark example
`Benchmark03.cs`	No direct serialized attachment found	Text rendering benchmark example
`Benchmark04.cs`	No direct serialized attachment found	Text rendering benchmark example
`CameraController.cs`	Main Camera	Example camera controls
`ChatController.cs`	Chat Controller	Example chat UI
`DropdownSample.cs`	Canvas	Example dropdown UI
`EnvMapAnimator.cs`	No direct serialized attachment found	Animates environment-map rotation
`ObjectSpin.cs`	Point Light - Blue, Point Light - Green, Point Light - Red, Spot Light - Background, Spotlight - Backlight, Spotlight - Blue, Spotlight - Green, Spotlight - Red, Spotlight - White, Unity Flat Logo	Demonstrates object rotation
`ShaderPropAnimator.cs`	No direct serialized attachment found	Animates shader properties
`SimpleScript.cs`	Simple Script	Demonstrates basic text scripting
`SkewTextExample.cs`	No direct serialized attachment found	Demonstrates skewed text
`TMP_DigitValidator.cs`	No direct serialized attachment found	Example text input validation
`TMP_ExampleScript_01.cs`	'Text Object #1', 'Text Object #2'	TextMesh Pro scripting example
`TMP_FrameRateCounter.cs`	Main Camera	Example frame rate display
`TMP_PhoneNumberValidator.cs`	No direct serialized attachment found	Example text input validation
`TMP_TextEventCheck.cs`	Event Processor	Example text event handling or inspection
`TMP_TextEventHandler.cs`	TextMeshPro, TextMeshPro Text	Example text event handling or inspection
`TMP_TextInfoDebugTool.cs`	TextMeshPro, TextMeshPro Text	Example text information debugging
`TMP_TextSelector_A.cs`	No direct serialized attachment found	Example text selection and interaction
`TMP_TextSelector_B.cs`	TextMeshPro Text	Example text selection and interaction
`TMP_UiFrameRateCounter.cs`	Canvas TMP, Canvas UI Text	Example frame rate display
`TMPro_InstructionOverlay.cs`	No direct serialized attachment found	Displays example instructions
`TeleType.cs`	TextMeshPro Text	Demonstrates typewriter text reveal
`TextConsoleSimulator.cs`	TextMeshPro Text	Simulates console text reveal
`TextMeshProFloatingText.cs`	No direct serialized attachment found	Demonstrates floating text
`TextMeshSpawner.cs`	No direct serialized attachment found	Spawns text objects
`VertexColorCycler.cs`	TextMeshPro Text	Example text vertex effect: ColorCycler
`VertexJitter.cs`	TextMeshPro Text	Example text vertex effect: Jitter
`VertexShakeA.cs`	No direct serialized attachment found	Example text vertex effect: ShakeA
`VertexShakeB.cs`	No direct serialized attachment found	Example text vertex effect: ShakeB
`VertexZoom.cs`	No direct serialized attachment found	Example text vertex effect: Zoom
`WarpTextExample.cs`	TextMeshPro Text	Demonstrates warped text
Notes
Prefab instances can inherit components from their source prefab; the attachment table is not a full runtime hierarchy reconstruction.
Editor tools are not attached to GameObjects and should not be run merely to open the existing levels.
No scripts or scenes were modified during this documentation review.
