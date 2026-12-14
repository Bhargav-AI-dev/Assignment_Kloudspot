# Factory Digital Twin

An interactive, single-floor factory scene built around the supplied FBX. The dashboard includes production, occupancy, indoor readings and outdoor weather. The scene uses Unity 6.6 (6000.6.12f1), Universal Render Pipeline, Timeline, TextMeshPro and the Input System. Unity classifies 6.6 as a Supported release. The assignment specifies LTS. This project was built and tested on 6.6 only.

![Exterior dashboard](Preview/Home.png)

[Interior](Preview/Interior.png) · [Zone dashboard](Preview/Zone.png) · [CCTV viewpoint](Preview/Camera.png)

## Run on Windows

[Download the Windows build from Google Drive](https://drive.google.com/file/d/1ev8IXb3X_jna3jqDKLAKA6f5ur4U34A8/view?usp=sharing)

Extract the entire Windows ZIP into a folder. Launch FactoryTwin.exe and keep the data folder and DLLs beside it. A landscape screen at 16:9 is recommended. Use Alt + F4 to exit. Only the weather tile requires internet access.

## Controls

| Action | Input |
| --- | --- |
| Orbit and zoom | Drag with the left mouse button over the model and scroll. CCTV uses fixed angles. |
| Return to the exterior and reset the camera | Home or H |
| Open the roof | Interior, the factory tooltip or I |
| Inspect a station | Choose a marker or row inside Interior, or use Zones or Z. Use the arrows to cycle stations. |
| CCTV | Camera view, CCTV or C. Pick a camera in the list. |
| Return from inspection | Escape goes to Interior. H goes directly Home. |
| Hide and restore the side panel | Click the X and then Show panel. |
| Refresh weather | Click the outdoor temperature tile at the upper right. |

Try pressing H while the roof is moving to reverse it. Check the lighting change as you move between Home and Interior. The data for each station spans 08:00 through 17:00. The peak is the hour with the highest occupancy.

## Open the project and build

1. Extract the source ZIP. In Unity Hub, add the folder containing Assets, Packages and ProjectSettings. Use Unity 6000.6.12f1 with Windows build support. Allow Package Manager to resolve dependencies.
2. Open Assets/Scenes/Factory.unity. Enter Play Mode. The saved Canvas provides the header and summary cards. Additional controls are created when the scene runs.
3. For a Windows executable choose Factory > Build Windows player. The build is written to Builds/Windows/FactoryTwin.exe. Alternatively use File > Build Profiles, select Windows x86-64 and include Factory.unity.
4. To run the optional automated player check, launch FactoryTwin.exe with the argument `-twinCheck`. It navigates the views, checks roof and lighting state, tests camera events and exits. Inspect Player.log for TWIN CHECK PASSED. Test previews are written under Application.persistentDataPath. Weather availability is logged separately.

## Design and data

- The original model stays linked in the scene. RoofAnimationController manually evaluates a reversible Timeline. It hides roof renderers at full lift. LightSwitch toggles six point lights.
- OrbitCameraController frames the selected mesh bounds and reserves space for the side panel. FactoryTwin handles navigation and updates the dashboard. TwinChart draws chart meshes using Unity UI. The station bounds are derived from named mesh groups on startup.
- Select Assets/Resources/FactorySettings.asset to edit location, station data, capacity and CCTV pitch, yaw and distance. Keep the five entries in their current order for stable camera IDs. Each station uses 10 hourly readings. Use matching FBX object prefixes.
- Production, machine state, indoor environmental sensors, occupancy and footfall are illustrative data. The facility footfall is a sum of station entries and may count repeat visitors. The green facility indicator represents the demo state.
- Outdoor data comes from [Open-Meteo](https://open-meteo.com/) through UnityWebRequest. Bengaluru is the configurable example site because no factory coordinates were supplied. Current temperature, relative humidity and weather code refresh every 10 minutes. The tile shows the site's local observation time. The top clock uses the computer's local time. On a network error the tile offers manual retry and retries after a minute. No API key is embedded.
- CCTV previews are rendered by the scene camera. Selecting a camera raises FactoryTwin.ON_CameraFeed_CLICK with an identifier from CAM_01 through CAM_05. For a Web build the plug-in in Assets/Plugins/WebGL also dispatches a browser event. A host can connect the selected ID to an authorized video source. No streams or web host were supplied. The browser bridge is included as source and was not tested in a Web build.

```js
window.addEventListener("ON_CameraFeed_CLICK", event => {
  console.log(event.detail.cameraId)
})
```

## Attribution

Factory model and UI reference supplied for the assessment. Distribute those assets only to authorized reviewers. Google Material Icons are provided under Apache 2.0. See LICENSE.txt and NOTICE.txt in Assets/Scripts/UI/Icons/Factory-UI-Icons. Weather data by [Open-Meteo](https://open-meteo.com/) under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
