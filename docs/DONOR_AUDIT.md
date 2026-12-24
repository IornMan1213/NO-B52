# What is left of the donor bomber

Written by the B-52 build (`B52Tools.B52DonorAudit`); do not edit by hand. The B-52 is built starting from the
game's FastBomber1 prefab. This lists everything still taken from it, compared with the donor prefab setting by
setting. A setting equal to the donor's is listed as a donor value, even where the value happens to be right for
the B-52: it was not chosen for the B-52. References between the B-52's own objects are wiring and are not counted,
nor is runtime state the game sets itself at spawn (ids, hit points, speed, g, fuel level and the like).

## Summary

- Components taken from the donor (copied, moved across or cloned): **210**; settings in them: 18011, of which **3052 still at the donor's value** (17%).
- Game components the builder added fresh (B-52 values throughout): 1 (Airbrake x1).
- Aircraft parameters: copied from the donor's; 3 of 239 settings still at the donor's value.
- Aircraft definition: copied from the donor's; 11 of 57 settings still at the donor's value.
- Game assets used: 58 (below).

## By component type

| Component | Count | Settings | Still donor | How |
|---|---|---|---|---|
| ParticleSystem | 20 | 12160 | 2432 | copied, cloned, moved |
| ParticleSystemRenderer | 20 | 1643 | 331 | copied, cloned, moved |
| AudioSource | 40 | 920 | 161 | copied, moved, cloned |
| Turbofan | 8 | 328 | 60 | cloned |
| JetNozzle | 8 | 208 | 32 | cloned |
| Aircraft | 1 | 32 | 12 | copied |
| Pilot | 5 | 65 | 10 | moved, cloned |
| LandingGear | 6 | 210 | 6 | copied |
| HighLiftDevice | 4 | 80 | 4 | copied |
| Rigidbody | 1 | 15 | 1 | copied |
| RadarJammer | 1 | 11 | 1 | copied |
| AutopilotPlane | 1 | 11 | 1 | copied |
| CockpitWarningLights | 1 | 2 | 1 | copied |
| NetworkIdentity | 1 | 10 | 0 | copied |
| SetGlobalParticles | 1 | 1 | 0 | copied |
| FlareEjector | 1 | 13 | 0 | copied |
| TargetDetector | 1 | 9 | 0 | copied |
| AeroPart | 28 | 1036 | 0 | copied |
| PowerSupply | 1 | 8 | 0 | copied |
| AircraftNetworkTransform | 1 | 2 | 0 | copied |
| NavLights | 1 | 7 | 0 | copied |
| VaporEffect | 1 | 33 | 0 | copied |
| ControlsFilter | 1 | 45 | 0 | copied |
| WeaponManager | 1 | 130 | 0 | copied |
| Cockpit | 1 | 30 | 0 | copied |
| TacScreenAudioSource | 1 | 0 | 0 | moved |
| CapsuleCollider | 13 | 130 | 0 | moved, cloned |
| Animator | 5 | 65 | 0 | moved, cloned |
| SkinnedMeshRenderer | 5 | 255 | 0 | moved, cloned |
| Radar | 1 | 17 | 0 | copied |
| TargetCam | 1 | 3 | 0 | copied |
| RadarLocator | 1 | 2 | 0 | copied |
| FuelTank | 11 | 176 | 0 | copied |
| ControlSurface | 7 | 112 | 0 | copied |
| MeshFilter | 2 | 2 | 0 | moved |
| MeshRenderer | 2 | 90 | 0 | moved |
| Light | 2 | 114 | 0 | moved |
| UniversalAdditionalLightData | 2 | 26 | 0 | moved |
| BayDoor | 2 | 10 | 0 | copied |

## Donor values, component by component

Grouped where several components share the same donor settings (e.g. the eight engines).

### AeroPart: ``

copied from (root); 0 of 30 settings still the donor's.

### AeroPart: `fuselage_F`

copied from fuselage_F; 0 of 38 settings still the donor's.

### AeroPart: `fuselage_F/cockpit`

copied from fuselage_F/fuselage_FF/cockpit; 0 of 38 settings still the donor's.

### AeroPart: `fuselage_R`

copied from fuselage_R; 0 of 38 settings still the donor's.

### AeroPart: `fuselage_R/hstab_L`

copied from wingroot_L/engines_L/nozzles_L; 0 of 37 settings still the donor's.

### AeroPart: `fuselage_R/hstab_L/elevator_L`

copied from wingroot_L/engines_L/nozzles_L/elevator_L; 0 of 37 settings still the donor's.

### AeroPart: `fuselage_R/hstab_R`

copied from wingroot_R/engines_R/nozzles_R; 0 of 37 settings still the donor's.

### AeroPart: `fuselage_R/hstab_R/elevator_R`

copied from wingroot_R/engines_R/nozzles_R/elevator_R; 0 of 37 settings still the donor's.

### AeroPart: `fuselage_R/tail`

copied from fuselage_R/tail; 0 of 37 settings still the donor's.

### AeroPart: `fuselage_R/tail/rudder`

copied from wingroot_L/engines_L/rudder_L; 0 of 37 settings still the donor's.

### AeroPart: `wingroot_L`

copied from wingroot_L; 0 of 37 settings still the donor's.

### AeroPart: 2: `wingroot_L/flap1_L`, `wingroot_L/wing1_L/flap2_L`

copied from wingroot_L/wing1_L/flap_L; 0 of 37 settings still the donor's.

### AeroPart: `wingroot_L/wing1_L`

copied from wingroot_L/wing1_L; 0 of 37 settings still the donor's.

### AeroPart: 2: `wingroot_L/wing1_L/pod1_L`, `wingroot_L/wing1_L/wing2_L/pod2_L`

copied from wingroot_L/engines_L; 0 of 38 settings still the donor's.

### AeroPart: `wingroot_L/wing1_L/spoilers_L`

copied from wingroot_L/wing1_L/wing2_L/aileron_L; 0 of 37 settings still the donor's.

### AeroPart: `wingroot_L/wing1_L/wing2_L`

copied from wingroot_L/wing1_L/wing2_L; 0 of 37 settings still the donor's.

### AeroPart: `wingroot_L/wing1_L/wing2_L/wingtip_L`

copied from wingroot_L/wing1_L/wing2_L/wingtip_L; 0 of 37 settings still the donor's.

### AeroPart: `wingroot_R`

copied from wingroot_R; 0 of 37 settings still the donor's.

### AeroPart: 2: `wingroot_R/flap1_R`, `wingroot_R/wing1_R/flap2_R`

copied from wingroot_R/wing1_R/flap_R; 0 of 37 settings still the donor's.

### AeroPart: `wingroot_R/wing1_R`

copied from wingroot_R/wing1_R; 0 of 37 settings still the donor's.

### AeroPart: 2: `wingroot_R/wing1_R/pod1_R`, `wingroot_R/wing1_R/wing2_R/pod2_R`

copied from wingroot_R/engines_R; 0 of 38 settings still the donor's.

### AeroPart: `wingroot_R/wing1_R/spoilers_R`

copied from wingroot_R/wing1_R/wing2_R/aileron_R; 0 of 37 settings still the donor's.

### AeroPart: `wingroot_R/wing1_R/wing2_R`

copied from wingroot_R/wing1_R/wing2_R; 0 of 37 settings still the donor's.

### AeroPart: `wingroot_R/wing1_R/wing2_R/wingtip_R`

copied from wingroot_R/wing1_R/wing2_R/wingtip_R; 0 of 37 settings still the donor's.

### Aircraft: ``

copied from (root); 12 of 32 settings still the donor's.

`unitAI`, `loadout._mounts.Array.size`, `distantAudio`, `useDirectionalAudio`, `turbineAirInteriorSound`, `turbineAirExteriorSound`, `turbineAirBasePitch`, `turbineAirPitchRange`, `flightSoundVolume`, `nozzles.Array.size`, `intakeFacing`, `exhaustFacing`

### AircraftNetworkTransform: ``

copied from (root); 0 of 2 settings still the donor's.

### Animator: 3: `fuselage_F/cockpit/EWO/pilot`, `fuselage_F/cockpit/RadarNav/pilot`, `fuselage_F/cockpit/Navigator/pilot`

cloned from fuselage_F/fuselage_FF/cockpit/WSO/pilot; 0 of 13 settings still the donor's.

### Animator: `fuselage_F/cockpit/Pilot/pilot`

moved from fuselage_F/fuselage_FF/cockpit/Pilot/pilot; 0 of 13 settings still the donor's.

### Animator: `fuselage_F/cockpit/WSO/pilot`

moved from fuselage_F/fuselage_FF/cockpit/WSO/pilot; 0 of 13 settings still the donor's.

### AudioSource: ``

copied from (root); 0 of 23 settings still the donor's.

### AudioSource: 6: `AircraftAudio`, `AircraftAudio`, `AircraftAudio`, `AircraftAudio`, `AircraftAudio`, `AircraftAudio`

moved from AircraftAudio; 23 of 23 settings still the donor's.

`OutputAudioMixerGroup`, `m_audioClip`, `m_Resource`, `m_PlayOnAwake`, `m_Volume`, `m_Pitch`, `Loop`, `Mute`, `Spatialize`, `SpatializePostEffects`, `Priority`, `DopplerLevel`, `MinDistance`, `MaxDistance`, `Pan2D`, `rolloffMode`, `BypassEffects`, `BypassListenerEffects`, `BypassReverbZones`, `rolloffCustomCurve`, `panLevelCustomCurve`, `spreadCustomCurve`, `reverbZoneMixCustomCurve`

### AudioSource: 2: `bayDoorHinge_L1/bayDoorHinge_L2/bayDoor_RL_fx`, `bayDoorHinge_R1/bayDoorHinge_R2/bayDoor_RL_fx`

copied from fuselage_R/bayDoorHinge_RL1/bayDoorHinge_RL2/bayDoor_RL; 0 of 23 settings still the donor's.

### AudioSource: `fuselage_F/cockpit/cockpit_int/TacScreenAudioSource`

moved from fuselage_F/fuselage_FF/cockpit/cockpit_int/TacScreenAudioSource; 23 of 23 settings still the donor's.

`OutputAudioMixerGroup`, `m_audioClip`, `m_Resource`, `m_PlayOnAwake`, `m_Volume`, `m_Pitch`, `Loop`, `Mute`, `Spatialize`, `SpatializePostEffects`, `Priority`, `DopplerLevel`, `MinDistance`, `MaxDistance`, `Pan2D`, `rolloffMode`, `BypassEffects`, `BypassListenerEffects`, `BypassReverbZones`, `rolloffCustomCurve`, `panLevelCustomCurve`, `spreadCustomCurve`, `reverbZoneMixCustomCurve`

### AudioSource: 4: `fuselage_F/gearHinge_FL/gear_FL_sprung/gear_FL_swivel/gear_unsprung_FL/wheel_LR_fx`, `fuselage_F/gearHinge_FR/gear_FR_sprung/gear_FR_swivel/gear_unsprung_FR/wheel_LR_fx`, `gearHinge_RL/gear_RL_sprung/gear_RL_swivel/gear_unsprung_RL/wheel_LR_fx`, `gearHinge_RR/gear_RR_sprung/gear_RR_swivel/gear_unsprung_RR/wheel_LR_fx`

copied from gearbay_L/gearMount_L/gearHinge_L/gear_L/gear_unsprung_L/bogey/wheel_LR; 0 of 23 settings still the donor's.

### AudioSource: 8: `wingroot_L/wing1_L/pod1_L/engine3`, `wingroot_L/wing1_L/pod1_L/engine4`, `wingroot_L/wing1_L/wing2_L/pod2_L/engine1`, `wingroot_L/wing1_L/wing2_L/pod2_L/engine2`, `wingroot_R/wing1_R/pod1_R/engine5`, `wingroot_R/wing1_R/pod1_R/engine6`, `wingroot_R/wing1_R/wing2_R/pod2_R/engine7`, `wingroot_R/wing1_R/wing2_R/pod2_R/engine8`

cloned from wingroot_L/engines_L/engine1; 0 of 23 settings still the donor's.

### AudioSource: 16: `wingroot_L/wing1_L/pod1_L/nozzle3`, `wingroot_L/wing1_L/pod1_L/nozzle3`, `wingroot_L/wing1_L/pod1_L/nozzle4`, `wingroot_L/wing1_L/pod1_L/nozzle4`, `wingroot_L/wing1_L/wing2_L/pod2_L/nozzle1`, `wingroot_L/wing1_L/wing2_L/pod2_L/nozzle1`, `wingroot_L/wing1_L/wing2_L/pod2_L/nozzle2`, `wingroot_L/wing1_L/wing2_L/pod2_L/nozzle2`, `wingroot_R/wing1_R/pod1_R/nozzle5`, `wingroot_R/wing1_R/pod1_R/nozzle5`, `wingroot_R/wing1_R/pod1_R/nozzle6`, `wingroot_R/wing1_R/pod1_R/nozzle6`, `wingroot_R/wing1_R/wing2_R/pod2_R/nozzle7`, `wingroot_R/wing1_R/wing2_R/pod2_R/nozzle7`, `wingroot_R/wing1_R/wing2_R/pod2_R/nozzle8`, `wingroot_R/wing1_R/wing2_R/pod2_R/nozzle8`

cloned from wingroot_L/engines_L/nozzles_L/nozzle1; 0 of 23 settings still the donor's.

### AudioSource: 2: `wingroot_L/wing1_L/wing2_L/wingtip_L/gearMount_OL/gearHinge_OL/gear_OL_sprung/gear_OL_swivel/gear_unsprung_OL/wheel_F_fx`, `wingroot_R/wing1_R/wing2_R/wingtip_R/gearMount_OR/gearHinge_OR/gear_OR_sprung/gear_OR_swivel/gear_unsprung_OR/wheel_F_fx`

copied from gearhinge_F/gear_F/gear_unsprung_F/wheel_F; 0 of 23 settings still the donor's.

### AutopilotPlane: `fuselage_F/cockpit`

copied from fuselage_F/fuselage_FF/cockpit; 1 of 11 settings still the donor's.

`bankLimit`

### BayDoor: 2: `bayDoorHinge_L1/bayDoorHinge_L2`, `bayDoorHinge_R1/bayDoorHinge_R2`

copied from fuselage_R/bayDoorHinge_RL1/bayDoorHinge_RL2; 0 of 5 settings still the donor's.

### CapsuleCollider: 3: `fuselage_F/cockpit/EWO`, `fuselage_F/cockpit/RadarNav`, `fuselage_F/cockpit/Navigator`

cloned from fuselage_F/fuselage_FF/cockpit/WSO; 0 of 10 settings still the donor's.

### CapsuleCollider: `fuselage_F/cockpit/Pilot`

moved from fuselage_F/fuselage_FF/cockpit/Pilot; 0 of 10 settings still the donor's.

### CapsuleCollider: `fuselage_F/cockpit/WSO`

moved from fuselage_F/fuselage_FF/cockpit/WSO; 0 of 10 settings still the donor's.

### CapsuleCollider: 8: `wingroot_L/wing1_L/pod1_L/engine3`, `wingroot_L/wing1_L/pod1_L/engine4`, `wingroot_L/wing1_L/wing2_L/pod2_L/engine1`, `wingroot_L/wing1_L/wing2_L/pod2_L/engine2`, `wingroot_R/wing1_R/pod1_R/engine5`, `wingroot_R/wing1_R/pod1_R/engine6`, `wingroot_R/wing1_R/wing2_R/pod2_R/engine7`, `wingroot_R/wing1_R/wing2_R/pod2_R/engine8`

cloned from wingroot_L/engines_L/engine1; 0 of 10 settings still the donor's.

### Cockpit: `fuselage_F/cockpit/cockpit_int`

copied from fuselage_F/fuselage_FF/cockpit/cockpit_int; 0 of 30 settings still the donor's.

### CockpitWarningLights: `fuselage_F/cockpit/cockpit_int`

copied from fuselage_F/fuselage_FF/cockpit/cockpit_int; 1 of 2 settings still the donor's.

`lightRenderers.Array.size`

### ControlsFilter: `fuselage_F/cockpit`

copied from fuselage_F/fuselage_FF/cockpit; 0 of 45 settings still the donor's.

### ControlSurface: 3: `fuselage_R/hstab_L`, `fuselage_R/hstab_L/elevator_L`, `fuselage_R/hstab_R`

copied from wingroot_L/engines_L/nozzles_L/elevator_L; 0 of 16 settings still the donor's.

### ControlSurface: `fuselage_R/hstab_R/elevator_R`

copied from wingroot_R/engines_R/nozzles_R/elevator_R; 0 of 16 settings still the donor's.

### ControlSurface: `fuselage_R/tail/rudder`

copied from wingroot_L/engines_L/rudder_L; 0 of 16 settings still the donor's.

### ControlSurface: `wingroot_L/wing1_L/spoilers_L`

copied from wingroot_L/wing1_L/wing2_L/aileron_L; 0 of 16 settings still the donor's.

### ControlSurface: `wingroot_R/wing1_R/spoilers_R`

copied from wingroot_R/wing1_R/wing2_R/aileron_R; 0 of 16 settings still the donor's.

### FlareEjector: ``

copied from (root); 0 of 13 settings still the donor's.

### FuelTank: `fuselage_F/tank_fuselage_F`

copied from fuselage_F; 0 of 16 settings still the donor's.

### FuelTank: `fuselage_R/tank_fuselage_R`

copied from fuselage_R; 0 of 16 settings still the donor's.

### FuelTank: `tank_B52`

copied from (root); 0 of 16 settings still the donor's.

### FuelTank: `wingroot_L/tank_wingroot_L`

copied from wingroot_L; 0 of 16 settings still the donor's.

### FuelTank: `wingroot_L/wing1_L/tank_wing1_L`

copied from wingroot_L/wing1_L; 0 of 16 settings still the donor's.

### FuelTank: 3: `wingroot_L/wing1_L/wing2_L/wingtip_L/tank_wingtip_L`, `wingroot_L/wing1_L/wing2_L/tank_wing2_L`, `wingroot_R/wing1_R/wing2_R/wingtip_R/tank_wingtip_R`

copied from wingroot_L/wing1_L/wing2_L; 0 of 16 settings still the donor's.

### FuelTank: `wingroot_R/tank_wingroot_R`

copied from wingroot_R; 0 of 16 settings still the donor's.

### FuelTank: `wingroot_R/wing1_R/tank_wing1_R`

copied from wingroot_R/wing1_R; 0 of 16 settings still the donor's.

### FuelTank: `wingroot_R/wing1_R/wing2_R/tank_wing2_R`

copied from wingroot_R/wing1_R/wing2_R; 0 of 16 settings still the donor's.

### HighLiftDevice: 2: `wingroot_L/flap1_L`, `wingroot_L/wing1_L/flap2_L`

copied from wingroot_L/wing1_L/flap_L; 1 of 20 settings still the donor's.

`highThrottleLimitPosition`

### HighLiftDevice: 2: `wingroot_R/flap1_R`, `wingroot_R/wing1_R/flap2_R`

copied from wingroot_R/wing1_R/flap_R; 1 of 20 settings still the donor's.

`highThrottleLimitPosition`

### JetNozzle: 8: `wingroot_L/wing1_L/pod1_L/nozzle3`, `wingroot_L/wing1_L/pod1_L/nozzle4`, `wingroot_L/wing1_L/wing2_L/pod2_L/nozzle1`, `wingroot_L/wing1_L/wing2_L/pod2_L/nozzle2`, `wingroot_R/wing1_R/pod1_R/nozzle5`, `wingroot_R/wing1_R/pod1_R/nozzle6`, `wingroot_R/wing1_R/wing2_R/pod2_R/nozzle7`, `wingroot_R/wing1_R/wing2_R/pod2_R/nozzle8`

cloned from wingroot_L/engines_L/nozzles_L/nozzle1; 4 of 26 settings still the donor's.

`thrustAudioVolume`, `camFacing`, `thrustRatio`, `rpmRatio`

### LandingGear: 4: `fuselage_F/gearHinge_FL/gear_FL_sprung`, `fuselage_F/gearHinge_FR/gear_FR_sprung`, `gearHinge_RL/gear_RL_sprung`, `gearHinge_RR/gear_RR_sprung`

copied from gearbay_L/gearMount_L/gearHinge_L/gear_L; 1 of 35 settings still the donor's.

`hingeBaseAngles`

### LandingGear: 2: `wingroot_L/wing1_L/wing2_L/wingtip_L/gearMount_OL/gearHinge_OL/gear_OL_sprung`, `wingroot_R/wing1_R/wing2_R/wingtip_R/gearMount_OR/gearHinge_OR/gear_OR_sprung`

copied from gearhinge_F/gear_F; 1 of 35 settings still the donor's.

`hingeBaseAngles`

### Light: `wingroot_L/wing1_L/wing2_L/wingtip_L/navlight_L/navlight_L_effects`

moved from wingroot_L/wing1_L/wing2_L/wingtip_L/navlight_L/navlight_L_effects; 0 of 57 settings still the donor's.

### Light: `wingroot_R/wing1_R/wing2_R/wingtip_R/navlight_R/navlight_R_effects`

moved from wingroot_R/wing1_R/wing2_R/wingtip_R/navlight_R/navlight_R_effects; 0 of 57 settings still the donor's.

### MeshFilter: `wingroot_L/wing1_L/wing2_L/wingtip_L/navlight_L`

moved from wingroot_L/wing1_L/wing2_L/wingtip_L/navlight_L; 0 of 1 settings still the donor's.

### MeshFilter: `wingroot_R/wing1_R/wing2_R/wingtip_R/navlight_R`

moved from wingroot_R/wing1_R/wing2_R/wingtip_R/navlight_R; 0 of 1 settings still the donor's.

### MeshRenderer: `wingroot_L/wing1_L/wing2_L/wingtip_L/navlight_L`

moved from wingroot_L/wing1_L/wing2_L/wingtip_L/navlight_L; 0 of 45 settings still the donor's.

### MeshRenderer: `wingroot_R/wing1_R/wing2_R/wingtip_R/navlight_R`

moved from wingroot_R/wing1_R/wing2_R/wingtip_R/navlight_R; 0 of 45 settings still the donor's.

### NavLights: ``

copied from (root); 0 of 7 settings still the donor's.

### NetworkIdentity: ``

copied from (root); 0 of 10 settings still the donor's.

### ParticleSystem: `contactSparks`

moved from contactSparks; 608 of 608 settings still the donor's.

`lengthInSec`, `simulationSpeed`, `stopAction`, `cullingMode`, `ringBufferMode`, `ringBufferLoopRange`, `emitterVelocityMode`, `looping`, `prewarm`, `playOnAwake`, `useUnscaledTime`, `autoRandomSeed`, `startDelay.minMaxState`, `startDelay.scalar`, `startDelay.minScalar`, `startDelay.maxCurve`, `startDelay.minCurve`, `moveWithTransform`, `moveWithCustomTransform`, `scalingMode`, `randomSeed`, `InitialModule.enabled`, `InitialModule.startLifetime.minMaxState`, `InitialModule.startLifetime.scalar`, `InitialModule.startLifetime.minScalar`, `InitialModule.startLifetime.maxCurve`, `InitialModule.startLifetime.minCurve`, `InitialModule.startSpeed.minMaxState`, `InitialModule.startSpeed.scalar`, `InitialModule.startSpeed.minScalar`, `InitialModule.startSpeed.maxCurve`, `InitialModule.startSpeed.minCurve`, `InitialModule.startColor.minMaxState`, `InitialModule.startColor.minColor`, `InitialModule.startColor.maxColor`, `InitialModule.startColor.maxGradient`, `InitialModule.startColor.minGradient`, `InitialModule.startSize.minMaxState`, `InitialModule.startSize.scalar`, `InitialModule.startSize.minScalar`, `InitialModule.startSize.maxCurve`, `InitialModule.startSize.minCurve`, `InitialModule.startSizeY.minMaxState`, `InitialModule.startSizeY.scalar`, `InitialModule.startSizeY.minScalar`, `InitialModule.startSizeY.maxCurve`, `InitialModule.startSizeY.minCurve`, `InitialModule.startSizeZ.minMaxState`, `InitialModule.startSizeZ.scalar`, `InitialModule.startSizeZ.minScalar`, `InitialModule.startSizeZ.maxCurve`, `InitialModule.startSizeZ.minCurve`, `InitialModule.startRotationX.minMaxState`, `InitialModule.startRotationX.scalar`, `InitialModule.startRotationX.minScalar`, `InitialModule.startRotationX.maxCurve`, `InitialModule.startRotationX.minCurve`, `InitialModule.startRotationY.minMaxState`, `InitialModule.startRotationY.scalar`, `InitialModule.startRotationY.minScalar`, `InitialModule.startRotationY.maxCurve`, `InitialModule.startRotationY.minCurve`, `InitialModule.startRotation.minMaxState`, `InitialModule.startRotation.scalar`, `InitialModule.startRotation.minScalar`, `InitialModule.startRotation.maxCurve`, `InitialModule.startRotation.minCurve`, `InitialModule.randomizeRotationDirection`, `InitialModule.gravitySource`, `InitialModule.maxNumParticles`, `InitialModule.customEmitterVelocity`, `InitialModule.size3D`, `InitialModule.rotation3D`, `InitialModule.gravityModifier.minMaxState`, `InitialModule.gravityModifier.scalar`, `InitialModule.gravityModifier.minScalar`, `InitialModule.gravityModifier.maxCurve`, `InitialModule.gravityModifier.minCurve`, `ShapeModule.enabled`, `ShapeModule.type`, `ShapeModule.angle`, `ShapeModule.length`, `ShapeModule.boxThickness`, `ShapeModule.radiusThickness`, `ShapeModule.donutRadius`, `ShapeModule.m_Position`, `ShapeModule.m_Rotation`, `ShapeModule.m_Scale`, `ShapeModule.placementMode`, `ShapeModule.m_MeshMaterialIndex`, `ShapeModule.m_MeshNormalOffset`, `ShapeModule.m_MeshSpawn.mode`, `ShapeModule.m_MeshSpawn.spread`, `ShapeModule.m_MeshSpawn.speed.minMaxState`, `ShapeModule.m_MeshSpawn.speed.scalar`, `ShapeModule.m_MeshSpawn.speed.minScalar`, `ShapeModule.m_MeshSpawn.speed.maxCurve`, `ShapeModule.m_MeshSpawn.speed.minCurve`, `ShapeModule.m_Mesh`, `ShapeModule.m_MeshRenderer`, `ShapeModule.m_SkinnedMeshRenderer`, `ShapeModule.m_Sprite`, `ShapeModule.m_SpriteRenderer`, `ShapeModule.m_UseMeshMaterialIndex`, `ShapeModule.m_UseMeshColors`, `ShapeModule.alignToDirection`, `ShapeModule.m_Texture`, `ShapeModule.m_TextureClipChannel`, `ShapeModule.m_TextureClipThreshold`, `ShapeModule.m_TextureUVChannel`, `ShapeModule.m_TextureColorAffectsParticles`, `ShapeModule.m_TextureAlphaAffectsParticles`, `ShapeModule.m_TextureBilinearFiltering`, `ShapeModule.randomDirectionAmount`, `ShapeModule.sphericalDirectionAmount`, `ShapeModule.randomPositionAmount`, `ShapeModule.radius.value`, `ShapeModule.radius.mode`, `ShapeModule.radius.spread`, `ShapeModule.radius.speed.minMaxState`, `ShapeModule.radius.speed.scalar`, `ShapeModule.radius.speed.minScalar`, `ShapeModule.radius.speed.maxCurve`, `ShapeModule.radius.speed.minCurve`, `ShapeModule.arc.value`, `ShapeModule.arc.mode`, `ShapeModule.arc.spread`, `ShapeModule.arc.speed.minMaxState`, `ShapeModule.arc.speed.scalar`, `ShapeModule.arc.speed.minScalar`, `ShapeModule.arc.speed.maxCurve`, `ShapeModule.arc.speed.minCurve`, `EmissionModule.enabled`, `EmissionModule.rateOverTime.minMaxState`, `EmissionModule.rateOverTime.scalar`, `EmissionModule.rateOverTime.minScalar`, `EmissionModule.rateOverTime.maxCurve`, `EmissionModule.rateOverTime.minCurve`, `EmissionModule.rateOverDistance.minMaxState`, `EmissionModule.rateOverDistance.scalar`, `EmissionModule.rateOverDistance.minScalar`, `EmissionModule.rateOverDistance.maxCurve`, `EmissionModule.rateOverDistance.minCurve`, `EmissionModule.m_BurstCount`, `EmissionModule.m_Bursts.Array.size`, `SizeModule.enabled`, `SizeModule.curve.minMaxState`, `SizeModule.curve.scalar`, `SizeModule.curve.minScalar`, `SizeModule.curve.maxCurve`, `SizeModule.curve.minCurve`, `SizeModule.y.minMaxState`, `SizeModule.y.scalar`, `SizeModule.y.minScalar`, `SizeModule.y.maxCurve`, `SizeModule.y.minCurve`, `SizeModule.z.minMaxState`, `SizeModule.z.scalar`, `SizeModule.z.minScalar`, `SizeModule.z.maxCurve`, `SizeModule.z.minCurve`, `SizeModule.separateAxes`, `RotationModule.enabled`, `RotationModule.x.minMaxState`, `RotationModule.x.scalar`, `RotationModule.x.minScalar`, `RotationModule.x.maxCurve`, `RotationModule.x.minCurve`, `RotationModule.y.minMaxState`, `RotationModule.y.scalar`, `RotationModule.y.minScalar`, `RotationModule.y.maxCurve`, `RotationModule.y.minCurve`, `RotationModule.curve.minMaxState`, `RotationModule.curve.scalar`, `RotationModule.curve.minScalar`, `RotationModule.curve.maxCurve`, `RotationModule.curve.minCurve`, `RotationModule.separateAxes`, `ColorModule.enabled`, `ColorModule.gradient.minMaxState`, `ColorModule.gradient.minColor`, `ColorModule.gradient.maxColor`, `ColorModule.gradient.maxGradient`, `ColorModule.gradient.minGradient`, `UVModule.enabled`, `UVModule.mode`, `UVModule.timeMode`, `UVModule.fps`, `UVModule.frameOverTime.minMaxState`, `UVModule.frameOverTime.scalar`, `UVModule.frameOverTime.minScalar`, `UVModule.frameOverTime.maxCurve`, `UVModule.frameOverTime.minCurve`, `UVModule.startFrame.minMaxState`, `UVModule.startFrame.scalar`, `UVModule.startFrame.minScalar`, `UVModule.startFrame.maxCurve`, `UVModule.startFrame.minCurve`, `UVModule.speedRange`, `UVModule.tilesX`, `UVModule.tilesY`, `UVModule.animationType`, `UVModule.rowIndex`, `UVModule.cycles`, `UVModule.uvChannelMask`, `UVModule.rowMode`, `UVModule.sprites.Array.size`, `UVModule.sprites[].sprite`, `UVModule.flipU`, `UVModule.flipV`, `VelocityModule.enabled`, `VelocityModule.x.minMaxState`, `VelocityModule.x.scalar`, `VelocityModule.x.minScalar`, `VelocityModule.x.maxCurve`, `VelocityModule.x.minCurve`, `VelocityModule.y.minMaxState`, `VelocityModule.y.scalar`, `VelocityModule.y.minScalar`, `VelocityModule.y.maxCurve`, `VelocityModule.y.minCurve`, `VelocityModule.z.minMaxState`, `VelocityModule.z.scalar`, `VelocityModule.z.minScalar`, `VelocityModule.z.maxCurve`, `VelocityModule.z.minCurve`, `VelocityModule.orbitalX.minMaxState`, `VelocityModule.orbitalX.scalar`, `VelocityModule.orbitalX.minScalar`, `VelocityModule.orbitalX.maxCurve`, `VelocityModule.orbitalX.minCurve`, `VelocityModule.orbitalY.minMaxState`, `VelocityModule.orbitalY.scalar`, `VelocityModule.orbitalY.minScalar`, `VelocityModule.orbitalY.maxCurve`, `VelocityModule.orbitalY.minCurve`, `VelocityModule.orbitalZ.minMaxState`, `VelocityModule.orbitalZ.scalar`, `VelocityModule.orbitalZ.minScalar`, `VelocityModule.orbitalZ.maxCurve`, `VelocityModule.orbitalZ.minCurve`, `VelocityModule.orbitalOffsetX.minMaxState`, `VelocityModule.orbitalOffsetX.scalar`, `VelocityModule.orbitalOffsetX.minScalar`, `VelocityModule.orbitalOffsetX.maxCurve`, `VelocityModule.orbitalOffsetX.minCurve`, `VelocityModule.orbitalOffsetY.minMaxState`, `VelocityModule.orbitalOffsetY.scalar`, `VelocityModule.orbitalOffsetY.minScalar`, `VelocityModule.orbitalOffsetY.maxCurve`, `VelocityModule.orbitalOffsetY.minCurve`, `VelocityModule.orbitalOffsetZ.minMaxState`, `VelocityModule.orbitalOffsetZ.scalar`, `VelocityModule.orbitalOffsetZ.minScalar`, `VelocityModule.orbitalOffsetZ.maxCurve`, `VelocityModule.orbitalOffsetZ.minCurve`, `VelocityModule.radial.minMaxState`, `VelocityModule.radial.scalar`, `VelocityModule.radial.minScalar`, `VelocityModule.radial.maxCurve`, `VelocityModule.radial.minCurve`, `VelocityModule.speedModifier.minMaxState`, `VelocityModule.speedModifier.scalar`, `VelocityModule.speedModifier.minScalar`, `VelocityModule.speedModifier.maxCurve`, `VelocityModule.speedModifier.minCurve`, `VelocityModule.inWorldSpace`, `InheritVelocityModule.enabled`, `InheritVelocityModule.m_Mode`, `InheritVelocityModule.m_Curve.minMaxState`, `InheritVelocityModule.m_Curve.scalar`, `InheritVelocityModule.m_Curve.minScalar`, `InheritVelocityModule.m_Curve.maxCurve`, `InheritVelocityModule.m_Curve.minCurve`, `LifetimeByEmitterSpeedModule.enabled`, `LifetimeByEmitterSpeedModule.m_Curve.minMaxState`, `LifetimeByEmitterSpeedModule.m_Curve.scalar`, `LifetimeByEmitterSpeedModule.m_Curve.minScalar`, `LifetimeByEmitterSpeedModule.m_Curve.maxCurve`, `LifetimeByEmitterSpeedModule.m_Curve.minCurve`, `LifetimeByEmitterSpeedModule.m_Range`, `ForceModule.enabled`, `ForceModule.x.minMaxState`, `ForceModule.x.scalar`, `ForceModule.x.minScalar`, `ForceModule.x.maxCurve`, `ForceModule.x.minCurve`, `ForceModule.y.minMaxState`, `ForceModule.y.scalar`, `ForceModule.y.minScalar`, `ForceModule.y.maxCurve`, `ForceModule.y.minCurve`, `ForceModule.z.minMaxState`, `ForceModule.z.scalar`, `ForceModule.z.minScalar`, `ForceModule.z.maxCurve`, `ForceModule.z.minCurve`, `ForceModule.inWorldSpace`, `ForceModule.randomizePerFrame`, `ExternalForcesModule.enabled`, `ExternalForcesModule.multiplierCurve.minMaxState`, `ExternalForcesModule.multiplierCurve.scalar`, `ExternalForcesModule.multiplierCurve.minScalar`, `ExternalForcesModule.multiplierCurve.maxCurve`, `ExternalForcesModule.multiplierCurve.minCurve`, `ExternalForcesModule.influenceFilter`, `ExternalForcesModule.influenceMask`, `ExternalForcesModule.influenceList.Array.size`, `ClampVelocityModule.enabled`, `ClampVelocityModule.x.minMaxState`, `ClampVelocityModule.x.scalar`, `ClampVelocityModule.x.minScalar`, `ClampVelocityModule.x.maxCurve`, `ClampVelocityModule.x.minCurve`, `ClampVelocityModule.y.minMaxState`, `ClampVelocityModule.y.scalar`, `ClampVelocityModule.y.minScalar`, `ClampVelocityModule.y.maxCurve`, `ClampVelocityModule.y.minCurve`, `ClampVelocityModule.z.minMaxState`, `ClampVelocityModule.z.scalar`, `ClampVelocityModule.z.minScalar`, `ClampVelocityModule.z.maxCurve`, `ClampVelocityModule.z.minCurve`, `ClampVelocityModule.magnitude.minMaxState`, `ClampVelocityModule.magnitude.scalar`, `ClampVelocityModule.magnitude.minScalar`, `ClampVelocityModule.magnitude.maxCurve`, `ClampVelocityModule.magnitude.minCurve`, `ClampVelocityModule.separateAxis`, `ClampVelocityModule.inWorldSpace`, `ClampVelocityModule.multiplyDragByParticleSize`, `ClampVelocityModule.multiplyDragByParticleVelocity`, `ClampVelocityModule.dampen`, `ClampVelocityModule.drag.minMaxState`, `ClampVelocityModule.drag.scalar`, `ClampVelocityModule.drag.minScalar`, `ClampVelocityModule.drag.maxCurve`, `ClampVelocityModule.drag.minCurve`, `NoiseModule.enabled`, `NoiseModule.strength.minMaxState`, `NoiseModule.strength.scalar`, `NoiseModule.strength.minScalar`, `NoiseModule.strength.maxCurve`, `NoiseModule.strength.minCurve`, `NoiseModule.strengthY.minMaxState`, `NoiseModule.strengthY.scalar`, `NoiseModule.strengthY.minScalar`, `NoiseModule.strengthY.maxCurve`, `NoiseModule.strengthY.minCurve`, `NoiseModule.strengthZ.minMaxState`, `NoiseModule.strengthZ.scalar`, `NoiseModule.strengthZ.minScalar`, `NoiseModule.strengthZ.maxCurve`, `NoiseModule.strengthZ.minCurve`, `NoiseModule.separateAxes`, `NoiseModule.frequency`, `NoiseModule.damping`, `NoiseModule.octaves`, `NoiseModule.octaveMultiplier`, `NoiseModule.octaveScale`, `NoiseModule.quality`, `NoiseModule.scrollSpeed.minMaxState`, `NoiseModule.scrollSpeed.scalar`, `NoiseModule.scrollSpeed.minScalar`, `NoiseModule.scrollSpeed.maxCurve`, `NoiseModule.scrollSpeed.minCurve`, `NoiseModule.remap.minMaxState`, `NoiseModule.remap.scalar`, `NoiseModule.remap.minScalar`, `NoiseModule.remap.maxCurve`, `NoiseModule.remap.minCurve`, `NoiseModule.remapY.minMaxState`, `NoiseModule.remapY.scalar`, `NoiseModule.remapY.minScalar`, `NoiseModule.remapY.maxCurve`, `NoiseModule.remapY.minCurve`, `NoiseModule.remapZ.minMaxState`, `NoiseModule.remapZ.scalar`, `NoiseModule.remapZ.minScalar`, `NoiseModule.remapZ.maxCurve`, `NoiseModule.remapZ.minCurve`, `NoiseModule.remapEnabled`, `NoiseModule.positionAmount.minMaxState`, `NoiseModule.positionAmount.scalar`, `NoiseModule.positionAmount.minScalar`, `NoiseModule.positionAmount.maxCurve`, `NoiseModule.positionAmount.minCurve`, `NoiseModule.rotationAmount.minMaxState`, `NoiseModule.rotationAmount.scalar`, `NoiseModule.rotationAmount.minScalar`, `NoiseModule.rotationAmount.maxCurve`, `NoiseModule.rotationAmount.minCurve`, `NoiseModule.sizeAmount.minMaxState`, `NoiseModule.sizeAmount.scalar`, `NoiseModule.sizeAmount.minScalar`, `NoiseModule.sizeAmount.maxCurve`, `NoiseModule.sizeAmount.minCurve`, `SizeBySpeedModule.enabled`, `SizeBySpeedModule.curve.minMaxState`, `SizeBySpeedModule.curve.scalar`, `SizeBySpeedModule.curve.minScalar`, `SizeBySpeedModule.curve.maxCurve`, `SizeBySpeedModule.curve.minCurve`, `SizeBySpeedModule.y.minMaxState`, `SizeBySpeedModule.y.scalar`, `SizeBySpeedModule.y.minScalar`, `SizeBySpeedModule.y.maxCurve`, `SizeBySpeedModule.y.minCurve`, `SizeBySpeedModule.z.minMaxState`, `SizeBySpeedModule.z.scalar`, `SizeBySpeedModule.z.minScalar`, `SizeBySpeedModule.z.maxCurve`, `SizeBySpeedModule.z.minCurve`, `SizeBySpeedModule.range`, `SizeBySpeedModule.separateAxes`, `RotationBySpeedModule.enabled`, `RotationBySpeedModule.x.minMaxState`, `RotationBySpeedModule.x.scalar`, `RotationBySpeedModule.x.minScalar`, `RotationBySpeedModule.x.maxCurve`, `RotationBySpeedModule.x.minCurve`, `RotationBySpeedModule.y.minMaxState`, `RotationBySpeedModule.y.scalar`, `RotationBySpeedModule.y.minScalar`, `RotationBySpeedModule.y.maxCurve`, `RotationBySpeedModule.y.minCurve`, `RotationBySpeedModule.curve.minMaxState`, `RotationBySpeedModule.curve.scalar`, `RotationBySpeedModule.curve.minScalar`, `RotationBySpeedModule.curve.maxCurve`, `RotationBySpeedModule.curve.minCurve`, `RotationBySpeedModule.separateAxes`, `RotationBySpeedModule.range`, `ColorBySpeedModule.enabled`, `ColorBySpeedModule.gradient.minMaxState`, `ColorBySpeedModule.gradient.minColor`, `ColorBySpeedModule.gradient.maxColor`, `ColorBySpeedModule.gradient.maxGradient`, `ColorBySpeedModule.gradient.minGradient`, `ColorBySpeedModule.range`, `CollisionModule.enabled`, `CollisionModule.type`, `CollisionModule.collisionMode`, `CollisionModule.colliderForce`, `CollisionModule.multiplyColliderForceByParticleSize`, `CollisionModule.multiplyColliderForceByParticleSpeed`, `CollisionModule.multiplyColliderForceByCollisionAngle`, `CollisionModule.m_Planes.Array.size`, `CollisionModule.m_Dampen.minMaxState`, `CollisionModule.m_Dampen.scalar`, `CollisionModule.m_Dampen.minScalar`, `CollisionModule.m_Dampen.maxCurve`, `CollisionModule.m_Dampen.minCurve`, `CollisionModule.m_Bounce.minMaxState`, `CollisionModule.m_Bounce.scalar`, `CollisionModule.m_Bounce.minScalar`, `CollisionModule.m_Bounce.maxCurve`, `CollisionModule.m_Bounce.minCurve`, `CollisionModule.m_EnergyLossOnCollision.minMaxState`, `CollisionModule.m_EnergyLossOnCollision.scalar`, `CollisionModule.m_EnergyLossOnCollision.minScalar`, `CollisionModule.m_EnergyLossOnCollision.maxCurve`, `CollisionModule.m_EnergyLossOnCollision.minCurve`, `CollisionModule.minKillSpeed`, `CollisionModule.maxKillSpeed`, `CollisionModule.radiusScale`, `CollisionModule.collidesWith`, `CollisionModule.maxCollisionShapes`, `CollisionModule.quality`, `CollisionModule.voxelSize`, `CollisionModule.collisionMessages`, `CollisionModule.collidesWithDynamic`, `CollisionModule.interiorCollisions`, `TriggerModule.enabled`, `TriggerModule.inside`, `TriggerModule.outside`, `TriggerModule.enter`, `TriggerModule.exit`, `TriggerModule.colliderQueryMode`, `TriggerModule.radiusScale`, `TriggerModule.primitives.Array.size`, `SubModule.enabled`, `SubModule.subEmitters.Array.size`, `SubModule.subEmitters[].emitter`, `SubModule.subEmitters[].type`, `SubModule.subEmitters[].properties`, `SubModule.subEmitters[].emitProbability`, `LightsModule.enabled`, `LightsModule.ratio`, `LightsModule.light`, `LightsModule.randomDistribution`, `LightsModule.color`, `LightsModule.range`, `LightsModule.intensity`, `LightsModule.rangeCurve.minMaxState`, `LightsModule.rangeCurve.scalar`, `LightsModule.rangeCurve.minScalar`, `LightsModule.rangeCurve.maxCurve`, `LightsModule.rangeCurve.minCurve`, `LightsModule.intensityCurve.minMaxState`, `LightsModule.intensityCurve.scalar`, `LightsModule.intensityCurve.minScalar`, `LightsModule.intensityCurve.maxCurve`, `LightsModule.intensityCurve.minCurve`, `LightsModule.maxLights`, `TrailModule.enabled`, `TrailModule.mode`, `TrailModule.ratio`, `TrailModule.lifetime.minMaxState`, `TrailModule.lifetime.scalar`, `TrailModule.lifetime.minScalar`, `TrailModule.lifetime.maxCurve`, `TrailModule.lifetime.minCurve`, `TrailModule.minVertexDistance`, `TrailModule.textureMode`, `TrailModule.textureScale`, `TrailModule.ribbonCount`, `TrailModule.shadowBias`, `TrailModule.worldSpace`, `TrailModule.dieWithParticles`, `TrailModule.sizeAffectsWidth`, `TrailModule.sizeAffectsLifetime`, `TrailModule.inheritParticleColor`, `TrailModule.generateLightingData`, `TrailModule.splitSubEmitterRibbons`, `TrailModule.attachRibbonsToTransform`, `TrailModule.colorOverLifetime.minMaxState`, `TrailModule.colorOverLifetime.minColor`, `TrailModule.colorOverLifetime.maxColor`, `TrailModule.colorOverLifetime.maxGradient`, `TrailModule.colorOverLifetime.minGradient`, `TrailModule.widthOverTrail.minMaxState`, `TrailModule.widthOverTrail.scalar`, `TrailModule.widthOverTrail.minScalar`, `TrailModule.widthOverTrail.maxCurve`, `TrailModule.widthOverTrail.minCurve`, `TrailModule.colorOverTrail.minMaxState`, `TrailModule.colorOverTrail.minColor`, `TrailModule.colorOverTrail.maxColor`, `TrailModule.colorOverTrail.maxGradient`, `TrailModule.colorOverTrail.minGradient`, `CustomDataModule.enabled`, `CustomDataModule.mode0`, `CustomDataModule.vectorComponentCount0`, `CustomDataModule.color0.minMaxState`, `CustomDataModule.color0.minColor`, `CustomDataModule.color0.maxColor`, `CustomDataModule.color0.maxGradient`, `CustomDataModule.color0.minGradient`, `CustomDataModule.colorLabel0`, `CustomDataModule.vector0_0.minMaxState`, `CustomDataModule.vector0_0.scalar`, `CustomDataModule.vector0_0.minScalar`, `CustomDataModule.vector0_0.maxCurve`, `CustomDataModule.vector0_0.minCurve`, `CustomDataModule.vectorLabel0_0`, `CustomDataModule.vector0_1.minMaxState`, `CustomDataModule.vector0_1.scalar`, `CustomDataModule.vector0_1.minScalar`, `CustomDataModule.vector0_1.maxCurve`, `CustomDataModule.vector0_1.minCurve`, `CustomDataModule.vectorLabel0_1`, `CustomDataModule.vector0_2.minMaxState`, `CustomDataModule.vector0_2.scalar`, `CustomDataModule.vector0_2.minScalar`, `CustomDataModule.vector0_2.maxCurve`, `CustomDataModule.vector0_2.minCurve`, `CustomDataModule.vectorLabel0_2`, `CustomDataModule.vector0_3.minMaxState`, `CustomDataModule.vector0_3.scalar`, `CustomDataModule.vector0_3.minScalar`, `CustomDataModule.vector0_3.maxCurve`, `CustomDataModule.vector0_3.minCurve`, `CustomDataModule.vectorLabel0_3`, `CustomDataModule.mode1`, `CustomDataModule.vectorComponentCount1`, `CustomDataModule.color1.minMaxState`, `CustomDataModule.color1.minColor`, `CustomDataModule.color1.maxColor`, `CustomDataModule.color1.maxGradient`, `CustomDataModule.color1.minGradient`, `CustomDataModule.colorLabel1`, `CustomDataModule.vector1_0.minMaxState`, `CustomDataModule.vector1_0.scalar`, `CustomDataModule.vector1_0.minScalar`, `CustomDataModule.vector1_0.maxCurve`, `CustomDataModule.vector1_0.minCurve`, `CustomDataModule.vectorLabel1_0`, `CustomDataModule.vector1_1.minMaxState`, `CustomDataModule.vector1_1.scalar`, `CustomDataModule.vector1_1.minScalar`, `CustomDataModule.vector1_1.maxCurve`, `CustomDataModule.vector1_1.minCurve`, `CustomDataModule.vectorLabel1_1`, `CustomDataModule.vector1_2.minMaxState`, `CustomDataModule.vector1_2.scalar`, `CustomDataModule.vector1_2.minScalar`, `CustomDataModule.vector1_2.maxCurve`, `CustomDataModule.vector1_2.minCurve`, `CustomDataModule.vectorLabel1_2`, `CustomDataModule.vector1_3.minMaxState`, `CustomDataModule.vector1_3.scalar`, `CustomDataModule.vector1_3.minScalar`, `CustomDataModule.vector1_3.maxCurve`, `CustomDataModule.vector1_3.minCurve`, `CustomDataModule.vectorLabel1_3`

### ParticleSystem: 4: `fuselage_F/gearHinge_FL/gear_FL_sprung/gear_FL_swivel/gear_unsprung_FL/wheel_LF_fx`, `fuselage_F/gearHinge_FR/gear_FR_sprung/gear_FR_swivel/gear_unsprung_FR/wheel_LF_fx`, `gearHinge_RL/gear_RL_sprung/gear_RL_swivel/gear_unsprung_RL/wheel_LF_fx`, `gearHinge_RR/gear_RR_sprung/gear_RR_swivel/gear_unsprung_RR/wheel_LF_fx`

copied from gearbay_L/gearMount_L/gearHinge_L/gear_L/gear_unsprung_L/bogey/wheel_LF; 0 of 608 settings still the donor's.

### ParticleSystem: `vaporCone`

moved from vaporCone; 608 of 608 settings still the donor's.

`lengthInSec`, `simulationSpeed`, `stopAction`, `cullingMode`, `ringBufferMode`, `ringBufferLoopRange`, `emitterVelocityMode`, `looping`, `prewarm`, `playOnAwake`, `useUnscaledTime`, `autoRandomSeed`, `startDelay.minMaxState`, `startDelay.scalar`, `startDelay.minScalar`, `startDelay.maxCurve`, `startDelay.minCurve`, `moveWithTransform`, `moveWithCustomTransform`, `scalingMode`, `randomSeed`, `InitialModule.enabled`, `InitialModule.startLifetime.minMaxState`, `InitialModule.startLifetime.scalar`, `InitialModule.startLifetime.minScalar`, `InitialModule.startLifetime.maxCurve`, `InitialModule.startLifetime.minCurve`, `InitialModule.startSpeed.minMaxState`, `InitialModule.startSpeed.scalar`, `InitialModule.startSpeed.minScalar`, `InitialModule.startSpeed.maxCurve`, `InitialModule.startSpeed.minCurve`, `InitialModule.startColor.minMaxState`, `InitialModule.startColor.minColor`, `InitialModule.startColor.maxColor`, `InitialModule.startColor.maxGradient`, `InitialModule.startColor.minGradient`, `InitialModule.startSize.minMaxState`, `InitialModule.startSize.scalar`, `InitialModule.startSize.minScalar`, `InitialModule.startSize.maxCurve`, `InitialModule.startSize.minCurve`, `InitialModule.startSizeY.minMaxState`, `InitialModule.startSizeY.scalar`, `InitialModule.startSizeY.minScalar`, `InitialModule.startSizeY.maxCurve`, `InitialModule.startSizeY.minCurve`, `InitialModule.startSizeZ.minMaxState`, `InitialModule.startSizeZ.scalar`, `InitialModule.startSizeZ.minScalar`, `InitialModule.startSizeZ.maxCurve`, `InitialModule.startSizeZ.minCurve`, `InitialModule.startRotationX.minMaxState`, `InitialModule.startRotationX.scalar`, `InitialModule.startRotationX.minScalar`, `InitialModule.startRotationX.maxCurve`, `InitialModule.startRotationX.minCurve`, `InitialModule.startRotationY.minMaxState`, `InitialModule.startRotationY.scalar`, `InitialModule.startRotationY.minScalar`, `InitialModule.startRotationY.maxCurve`, `InitialModule.startRotationY.minCurve`, `InitialModule.startRotation.minMaxState`, `InitialModule.startRotation.scalar`, `InitialModule.startRotation.minScalar`, `InitialModule.startRotation.maxCurve`, `InitialModule.startRotation.minCurve`, `InitialModule.randomizeRotationDirection`, `InitialModule.gravitySource`, `InitialModule.maxNumParticles`, `InitialModule.customEmitterVelocity`, `InitialModule.size3D`, `InitialModule.rotation3D`, `InitialModule.gravityModifier.minMaxState`, `InitialModule.gravityModifier.scalar`, `InitialModule.gravityModifier.minScalar`, `InitialModule.gravityModifier.maxCurve`, `InitialModule.gravityModifier.minCurve`, `ShapeModule.enabled`, `ShapeModule.type`, `ShapeModule.angle`, `ShapeModule.length`, `ShapeModule.boxThickness`, `ShapeModule.radiusThickness`, `ShapeModule.donutRadius`, `ShapeModule.m_Position`, `ShapeModule.m_Rotation`, `ShapeModule.m_Scale`, `ShapeModule.placementMode`, `ShapeModule.m_MeshMaterialIndex`, `ShapeModule.m_MeshNormalOffset`, `ShapeModule.m_MeshSpawn.mode`, `ShapeModule.m_MeshSpawn.spread`, `ShapeModule.m_MeshSpawn.speed.minMaxState`, `ShapeModule.m_MeshSpawn.speed.scalar`, `ShapeModule.m_MeshSpawn.speed.minScalar`, `ShapeModule.m_MeshSpawn.speed.maxCurve`, `ShapeModule.m_MeshSpawn.speed.minCurve`, `ShapeModule.m_Mesh`, `ShapeModule.m_MeshRenderer`, `ShapeModule.m_SkinnedMeshRenderer`, `ShapeModule.m_Sprite`, `ShapeModule.m_SpriteRenderer`, `ShapeModule.m_UseMeshMaterialIndex`, `ShapeModule.m_UseMeshColors`, `ShapeModule.alignToDirection`, `ShapeModule.m_Texture`, `ShapeModule.m_TextureClipChannel`, `ShapeModule.m_TextureClipThreshold`, `ShapeModule.m_TextureUVChannel`, `ShapeModule.m_TextureColorAffectsParticles`, `ShapeModule.m_TextureAlphaAffectsParticles`, `ShapeModule.m_TextureBilinearFiltering`, `ShapeModule.randomDirectionAmount`, `ShapeModule.sphericalDirectionAmount`, `ShapeModule.randomPositionAmount`, `ShapeModule.radius.value`, `ShapeModule.radius.mode`, `ShapeModule.radius.spread`, `ShapeModule.radius.speed.minMaxState`, `ShapeModule.radius.speed.scalar`, `ShapeModule.radius.speed.minScalar`, `ShapeModule.radius.speed.maxCurve`, `ShapeModule.radius.speed.minCurve`, `ShapeModule.arc.value`, `ShapeModule.arc.mode`, `ShapeModule.arc.spread`, `ShapeModule.arc.speed.minMaxState`, `ShapeModule.arc.speed.scalar`, `ShapeModule.arc.speed.minScalar`, `ShapeModule.arc.speed.maxCurve`, `ShapeModule.arc.speed.minCurve`, `EmissionModule.enabled`, `EmissionModule.rateOverTime.minMaxState`, `EmissionModule.rateOverTime.scalar`, `EmissionModule.rateOverTime.minScalar`, `EmissionModule.rateOverTime.maxCurve`, `EmissionModule.rateOverTime.minCurve`, `EmissionModule.rateOverDistance.minMaxState`, `EmissionModule.rateOverDistance.scalar`, `EmissionModule.rateOverDistance.minScalar`, `EmissionModule.rateOverDistance.maxCurve`, `EmissionModule.rateOverDistance.minCurve`, `EmissionModule.m_BurstCount`, `EmissionModule.m_Bursts.Array.size`, `SizeModule.enabled`, `SizeModule.curve.minMaxState`, `SizeModule.curve.scalar`, `SizeModule.curve.minScalar`, `SizeModule.curve.maxCurve`, `SizeModule.curve.minCurve`, `SizeModule.y.minMaxState`, `SizeModule.y.scalar`, `SizeModule.y.minScalar`, `SizeModule.y.maxCurve`, `SizeModule.y.minCurve`, `SizeModule.z.minMaxState`, `SizeModule.z.scalar`, `SizeModule.z.minScalar`, `SizeModule.z.maxCurve`, `SizeModule.z.minCurve`, `SizeModule.separateAxes`, `RotationModule.enabled`, `RotationModule.x.minMaxState`, `RotationModule.x.scalar`, `RotationModule.x.minScalar`, `RotationModule.x.maxCurve`, `RotationModule.x.minCurve`, `RotationModule.y.minMaxState`, `RotationModule.y.scalar`, `RotationModule.y.minScalar`, `RotationModule.y.maxCurve`, `RotationModule.y.minCurve`, `RotationModule.curve.minMaxState`, `RotationModule.curve.scalar`, `RotationModule.curve.minScalar`, `RotationModule.curve.maxCurve`, `RotationModule.curve.minCurve`, `RotationModule.separateAxes`, `ColorModule.enabled`, `ColorModule.gradient.minMaxState`, `ColorModule.gradient.minColor`, `ColorModule.gradient.maxColor`, `ColorModule.gradient.maxGradient`, `ColorModule.gradient.minGradient`, `UVModule.enabled`, `UVModule.mode`, `UVModule.timeMode`, `UVModule.fps`, `UVModule.frameOverTime.minMaxState`, `UVModule.frameOverTime.scalar`, `UVModule.frameOverTime.minScalar`, `UVModule.frameOverTime.maxCurve`, `UVModule.frameOverTime.minCurve`, `UVModule.startFrame.minMaxState`, `UVModule.startFrame.scalar`, `UVModule.startFrame.minScalar`, `UVModule.startFrame.maxCurve`, `UVModule.startFrame.minCurve`, `UVModule.speedRange`, `UVModule.tilesX`, `UVModule.tilesY`, `UVModule.animationType`, `UVModule.rowIndex`, `UVModule.cycles`, `UVModule.uvChannelMask`, `UVModule.rowMode`, `UVModule.sprites.Array.size`, `UVModule.sprites[].sprite`, `UVModule.flipU`, `UVModule.flipV`, `VelocityModule.enabled`, `VelocityModule.x.minMaxState`, `VelocityModule.x.scalar`, `VelocityModule.x.minScalar`, `VelocityModule.x.maxCurve`, `VelocityModule.x.minCurve`, `VelocityModule.y.minMaxState`, `VelocityModule.y.scalar`, `VelocityModule.y.minScalar`, `VelocityModule.y.maxCurve`, `VelocityModule.y.minCurve`, `VelocityModule.z.minMaxState`, `VelocityModule.z.scalar`, `VelocityModule.z.minScalar`, `VelocityModule.z.maxCurve`, `VelocityModule.z.minCurve`, `VelocityModule.orbitalX.minMaxState`, `VelocityModule.orbitalX.scalar`, `VelocityModule.orbitalX.minScalar`, `VelocityModule.orbitalX.maxCurve`, `VelocityModule.orbitalX.minCurve`, `VelocityModule.orbitalY.minMaxState`, `VelocityModule.orbitalY.scalar`, `VelocityModule.orbitalY.minScalar`, `VelocityModule.orbitalY.maxCurve`, `VelocityModule.orbitalY.minCurve`, `VelocityModule.orbitalZ.minMaxState`, `VelocityModule.orbitalZ.scalar`, `VelocityModule.orbitalZ.minScalar`, `VelocityModule.orbitalZ.maxCurve`, `VelocityModule.orbitalZ.minCurve`, `VelocityModule.orbitalOffsetX.minMaxState`, `VelocityModule.orbitalOffsetX.scalar`, `VelocityModule.orbitalOffsetX.minScalar`, `VelocityModule.orbitalOffsetX.maxCurve`, `VelocityModule.orbitalOffsetX.minCurve`, `VelocityModule.orbitalOffsetY.minMaxState`, `VelocityModule.orbitalOffsetY.scalar`, `VelocityModule.orbitalOffsetY.minScalar`, `VelocityModule.orbitalOffsetY.maxCurve`, `VelocityModule.orbitalOffsetY.minCurve`, `VelocityModule.orbitalOffsetZ.minMaxState`, `VelocityModule.orbitalOffsetZ.scalar`, `VelocityModule.orbitalOffsetZ.minScalar`, `VelocityModule.orbitalOffsetZ.maxCurve`, `VelocityModule.orbitalOffsetZ.minCurve`, `VelocityModule.radial.minMaxState`, `VelocityModule.radial.scalar`, `VelocityModule.radial.minScalar`, `VelocityModule.radial.maxCurve`, `VelocityModule.radial.minCurve`, `VelocityModule.speedModifier.minMaxState`, `VelocityModule.speedModifier.scalar`, `VelocityModule.speedModifier.minScalar`, `VelocityModule.speedModifier.maxCurve`, `VelocityModule.speedModifier.minCurve`, `VelocityModule.inWorldSpace`, `InheritVelocityModule.enabled`, `InheritVelocityModule.m_Mode`, `InheritVelocityModule.m_Curve.minMaxState`, `InheritVelocityModule.m_Curve.scalar`, `InheritVelocityModule.m_Curve.minScalar`, `InheritVelocityModule.m_Curve.maxCurve`, `InheritVelocityModule.m_Curve.minCurve`, `LifetimeByEmitterSpeedModule.enabled`, `LifetimeByEmitterSpeedModule.m_Curve.minMaxState`, `LifetimeByEmitterSpeedModule.m_Curve.scalar`, `LifetimeByEmitterSpeedModule.m_Curve.minScalar`, `LifetimeByEmitterSpeedModule.m_Curve.maxCurve`, `LifetimeByEmitterSpeedModule.m_Curve.minCurve`, `LifetimeByEmitterSpeedModule.m_Range`, `ForceModule.enabled`, `ForceModule.x.minMaxState`, `ForceModule.x.scalar`, `ForceModule.x.minScalar`, `ForceModule.x.maxCurve`, `ForceModule.x.minCurve`, `ForceModule.y.minMaxState`, `ForceModule.y.scalar`, `ForceModule.y.minScalar`, `ForceModule.y.maxCurve`, `ForceModule.y.minCurve`, `ForceModule.z.minMaxState`, `ForceModule.z.scalar`, `ForceModule.z.minScalar`, `ForceModule.z.maxCurve`, `ForceModule.z.minCurve`, `ForceModule.inWorldSpace`, `ForceModule.randomizePerFrame`, `ExternalForcesModule.enabled`, `ExternalForcesModule.multiplierCurve.minMaxState`, `ExternalForcesModule.multiplierCurve.scalar`, `ExternalForcesModule.multiplierCurve.minScalar`, `ExternalForcesModule.multiplierCurve.maxCurve`, `ExternalForcesModule.multiplierCurve.minCurve`, `ExternalForcesModule.influenceFilter`, `ExternalForcesModule.influenceMask`, `ExternalForcesModule.influenceList.Array.size`, `ClampVelocityModule.enabled`, `ClampVelocityModule.x.minMaxState`, `ClampVelocityModule.x.scalar`, `ClampVelocityModule.x.minScalar`, `ClampVelocityModule.x.maxCurve`, `ClampVelocityModule.x.minCurve`, `ClampVelocityModule.y.minMaxState`, `ClampVelocityModule.y.scalar`, `ClampVelocityModule.y.minScalar`, `ClampVelocityModule.y.maxCurve`, `ClampVelocityModule.y.minCurve`, `ClampVelocityModule.z.minMaxState`, `ClampVelocityModule.z.scalar`, `ClampVelocityModule.z.minScalar`, `ClampVelocityModule.z.maxCurve`, `ClampVelocityModule.z.minCurve`, `ClampVelocityModule.magnitude.minMaxState`, `ClampVelocityModule.magnitude.scalar`, `ClampVelocityModule.magnitude.minScalar`, `ClampVelocityModule.magnitude.maxCurve`, `ClampVelocityModule.magnitude.minCurve`, `ClampVelocityModule.separateAxis`, `ClampVelocityModule.inWorldSpace`, `ClampVelocityModule.multiplyDragByParticleSize`, `ClampVelocityModule.multiplyDragByParticleVelocity`, `ClampVelocityModule.dampen`, `ClampVelocityModule.drag.minMaxState`, `ClampVelocityModule.drag.scalar`, `ClampVelocityModule.drag.minScalar`, `ClampVelocityModule.drag.maxCurve`, `ClampVelocityModule.drag.minCurve`, `NoiseModule.enabled`, `NoiseModule.strength.minMaxState`, `NoiseModule.strength.scalar`, `NoiseModule.strength.minScalar`, `NoiseModule.strength.maxCurve`, `NoiseModule.strength.minCurve`, `NoiseModule.strengthY.minMaxState`, `NoiseModule.strengthY.scalar`, `NoiseModule.strengthY.minScalar`, `NoiseModule.strengthY.maxCurve`, `NoiseModule.strengthY.minCurve`, `NoiseModule.strengthZ.minMaxState`, `NoiseModule.strengthZ.scalar`, `NoiseModule.strengthZ.minScalar`, `NoiseModule.strengthZ.maxCurve`, `NoiseModule.strengthZ.minCurve`, `NoiseModule.separateAxes`, `NoiseModule.frequency`, `NoiseModule.damping`, `NoiseModule.octaves`, `NoiseModule.octaveMultiplier`, `NoiseModule.octaveScale`, `NoiseModule.quality`, `NoiseModule.scrollSpeed.minMaxState`, `NoiseModule.scrollSpeed.scalar`, `NoiseModule.scrollSpeed.minScalar`, `NoiseModule.scrollSpeed.maxCurve`, `NoiseModule.scrollSpeed.minCurve`, `NoiseModule.remap.minMaxState`, `NoiseModule.remap.scalar`, `NoiseModule.remap.minScalar`, `NoiseModule.remap.maxCurve`, `NoiseModule.remap.minCurve`, `NoiseModule.remapY.minMaxState`, `NoiseModule.remapY.scalar`, `NoiseModule.remapY.minScalar`, `NoiseModule.remapY.maxCurve`, `NoiseModule.remapY.minCurve`, `NoiseModule.remapZ.minMaxState`, `NoiseModule.remapZ.scalar`, `NoiseModule.remapZ.minScalar`, `NoiseModule.remapZ.maxCurve`, `NoiseModule.remapZ.minCurve`, `NoiseModule.remapEnabled`, `NoiseModule.positionAmount.minMaxState`, `NoiseModule.positionAmount.scalar`, `NoiseModule.positionAmount.minScalar`, `NoiseModule.positionAmount.maxCurve`, `NoiseModule.positionAmount.minCurve`, `NoiseModule.rotationAmount.minMaxState`, `NoiseModule.rotationAmount.scalar`, `NoiseModule.rotationAmount.minScalar`, `NoiseModule.rotationAmount.maxCurve`, `NoiseModule.rotationAmount.minCurve`, `NoiseModule.sizeAmount.minMaxState`, `NoiseModule.sizeAmount.scalar`, `NoiseModule.sizeAmount.minScalar`, `NoiseModule.sizeAmount.maxCurve`, `NoiseModule.sizeAmount.minCurve`, `SizeBySpeedModule.enabled`, `SizeBySpeedModule.curve.minMaxState`, `SizeBySpeedModule.curve.scalar`, `SizeBySpeedModule.curve.minScalar`, `SizeBySpeedModule.curve.maxCurve`, `SizeBySpeedModule.curve.minCurve`, `SizeBySpeedModule.y.minMaxState`, `SizeBySpeedModule.y.scalar`, `SizeBySpeedModule.y.minScalar`, `SizeBySpeedModule.y.maxCurve`, `SizeBySpeedModule.y.minCurve`, `SizeBySpeedModule.z.minMaxState`, `SizeBySpeedModule.z.scalar`, `SizeBySpeedModule.z.minScalar`, `SizeBySpeedModule.z.maxCurve`, `SizeBySpeedModule.z.minCurve`, `SizeBySpeedModule.range`, `SizeBySpeedModule.separateAxes`, `RotationBySpeedModule.enabled`, `RotationBySpeedModule.x.minMaxState`, `RotationBySpeedModule.x.scalar`, `RotationBySpeedModule.x.minScalar`, `RotationBySpeedModule.x.maxCurve`, `RotationBySpeedModule.x.minCurve`, `RotationBySpeedModule.y.minMaxState`, `RotationBySpeedModule.y.scalar`, `RotationBySpeedModule.y.minScalar`, `RotationBySpeedModule.y.maxCurve`, `RotationBySpeedModule.y.minCurve`, `RotationBySpeedModule.curve.minMaxState`, `RotationBySpeedModule.curve.scalar`, `RotationBySpeedModule.curve.minScalar`, `RotationBySpeedModule.curve.maxCurve`, `RotationBySpeedModule.curve.minCurve`, `RotationBySpeedModule.separateAxes`, `RotationBySpeedModule.range`, `ColorBySpeedModule.enabled`, `ColorBySpeedModule.gradient.minMaxState`, `ColorBySpeedModule.gradient.minColor`, `ColorBySpeedModule.gradient.maxColor`, `ColorBySpeedModule.gradient.maxGradient`, `ColorBySpeedModule.gradient.minGradient`, `ColorBySpeedModule.range`, `CollisionModule.enabled`, `CollisionModule.type`, `CollisionModule.collisionMode`, `CollisionModule.colliderForce`, `CollisionModule.multiplyColliderForceByParticleSize`, `CollisionModule.multiplyColliderForceByParticleSpeed`, `CollisionModule.multiplyColliderForceByCollisionAngle`, `CollisionModule.m_Planes.Array.size`, `CollisionModule.m_Dampen.minMaxState`, `CollisionModule.m_Dampen.scalar`, `CollisionModule.m_Dampen.minScalar`, `CollisionModule.m_Dampen.maxCurve`, `CollisionModule.m_Dampen.minCurve`, `CollisionModule.m_Bounce.minMaxState`, `CollisionModule.m_Bounce.scalar`, `CollisionModule.m_Bounce.minScalar`, `CollisionModule.m_Bounce.maxCurve`, `CollisionModule.m_Bounce.minCurve`, `CollisionModule.m_EnergyLossOnCollision.minMaxState`, `CollisionModule.m_EnergyLossOnCollision.scalar`, `CollisionModule.m_EnergyLossOnCollision.minScalar`, `CollisionModule.m_EnergyLossOnCollision.maxCurve`, `CollisionModule.m_EnergyLossOnCollision.minCurve`, `CollisionModule.minKillSpeed`, `CollisionModule.maxKillSpeed`, `CollisionModule.radiusScale`, `CollisionModule.collidesWith`, `CollisionModule.maxCollisionShapes`, `CollisionModule.quality`, `CollisionModule.voxelSize`, `CollisionModule.collisionMessages`, `CollisionModule.collidesWithDynamic`, `CollisionModule.interiorCollisions`, `TriggerModule.enabled`, `TriggerModule.inside`, `TriggerModule.outside`, `TriggerModule.enter`, `TriggerModule.exit`, `TriggerModule.colliderQueryMode`, `TriggerModule.radiusScale`, `TriggerModule.primitives.Array.size`, `SubModule.enabled`, `SubModule.subEmitters.Array.size`, `SubModule.subEmitters[].emitter`, `SubModule.subEmitters[].type`, `SubModule.subEmitters[].properties`, `SubModule.subEmitters[].emitProbability`, `LightsModule.enabled`, `LightsModule.ratio`, `LightsModule.light`, `LightsModule.randomDistribution`, `LightsModule.color`, `LightsModule.range`, `LightsModule.intensity`, `LightsModule.rangeCurve.minMaxState`, `LightsModule.rangeCurve.scalar`, `LightsModule.rangeCurve.minScalar`, `LightsModule.rangeCurve.maxCurve`, `LightsModule.rangeCurve.minCurve`, `LightsModule.intensityCurve.minMaxState`, `LightsModule.intensityCurve.scalar`, `LightsModule.intensityCurve.minScalar`, `LightsModule.intensityCurve.maxCurve`, `LightsModule.intensityCurve.minCurve`, `LightsModule.maxLights`, `TrailModule.enabled`, `TrailModule.mode`, `TrailModule.ratio`, `TrailModule.lifetime.minMaxState`, `TrailModule.lifetime.scalar`, `TrailModule.lifetime.minScalar`, `TrailModule.lifetime.maxCurve`, `TrailModule.lifetime.minCurve`, `TrailModule.minVertexDistance`, `TrailModule.textureMode`, `TrailModule.textureScale`, `TrailModule.ribbonCount`, `TrailModule.shadowBias`, `TrailModule.worldSpace`, `TrailModule.dieWithParticles`, `TrailModule.sizeAffectsWidth`, `TrailModule.sizeAffectsLifetime`, `TrailModule.inheritParticleColor`, `TrailModule.generateLightingData`, `TrailModule.splitSubEmitterRibbons`, `TrailModule.attachRibbonsToTransform`, `TrailModule.colorOverLifetime.minMaxState`, `TrailModule.colorOverLifetime.minColor`, `TrailModule.colorOverLifetime.maxColor`, `TrailModule.colorOverLifetime.maxGradient`, `TrailModule.colorOverLifetime.minGradient`, `TrailModule.widthOverTrail.minMaxState`, `TrailModule.widthOverTrail.scalar`, `TrailModule.widthOverTrail.minScalar`, `TrailModule.widthOverTrail.maxCurve`, `TrailModule.widthOverTrail.minCurve`, `TrailModule.colorOverTrail.minMaxState`, `TrailModule.colorOverTrail.minColor`, `TrailModule.colorOverTrail.maxColor`, `TrailModule.colorOverTrail.maxGradient`, `TrailModule.colorOverTrail.minGradient`, `CustomDataModule.enabled`, `CustomDataModule.mode0`, `CustomDataModule.vectorComponentCount0`, `CustomDataModule.color0.minMaxState`, `CustomDataModule.color0.minColor`, `CustomDataModule.color0.maxColor`, `CustomDataModule.color0.maxGradient`, `CustomDataModule.color0.minGradient`, `CustomDataModule.colorLabel0`, `CustomDataModule.vector0_0.minMaxState`, `CustomDataModule.vector0_0.scalar`, `CustomDataModule.vector0_0.minScalar`, `CustomDataModule.vector0_0.maxCurve`, `CustomDataModule.vector0_0.minCurve`, `CustomDataModule.vectorLabel0_0`, `CustomDataModule.vector0_1.minMaxState`, `CustomDataModule.vector0_1.scalar`, `CustomDataModule.vector0_1.minScalar`, `CustomDataModule.vector0_1.maxCurve`, `CustomDataModule.vector0_1.minCurve`, `CustomDataModule.vectorLabel0_1`, `CustomDataModule.vector0_2.minMaxState`, `CustomDataModule.vector0_2.scalar`, `CustomDataModule.vector0_2.minScalar`, `CustomDataModule.vector0_2.maxCurve`, `CustomDataModule.vector0_2.minCurve`, `CustomDataModule.vectorLabel0_2`, `CustomDataModule.vector0_3.minMaxState`, `CustomDataModule.vector0_3.scalar`, `CustomDataModule.vector0_3.minScalar`, `CustomDataModule.vector0_3.maxCurve`, `CustomDataModule.vector0_3.minCurve`, `CustomDataModule.vectorLabel0_3`, `CustomDataModule.mode1`, `CustomDataModule.vectorComponentCount1`, `CustomDataModule.color1.minMaxState`, `CustomDataModule.color1.minColor`, `CustomDataModule.color1.maxColor`, `CustomDataModule.color1.maxGradient`, `CustomDataModule.color1.minGradient`, `CustomDataModule.colorLabel1`, `CustomDataModule.vector1_0.minMaxState`, `CustomDataModule.vector1_0.scalar`, `CustomDataModule.vector1_0.minScalar`, `CustomDataModule.vector1_0.maxCurve`, `CustomDataModule.vector1_0.minCurve`, `CustomDataModule.vectorLabel1_0`, `CustomDataModule.vector1_1.minMaxState`, `CustomDataModule.vector1_1.scalar`, `CustomDataModule.vector1_1.minScalar`, `CustomDataModule.vector1_1.maxCurve`, `CustomDataModule.vector1_1.minCurve`, `CustomDataModule.vectorLabel1_1`, `CustomDataModule.vector1_2.minMaxState`, `CustomDataModule.vector1_2.scalar`, `CustomDataModule.vector1_2.minScalar`, `CustomDataModule.vector1_2.maxCurve`, `CustomDataModule.vector1_2.minCurve`, `CustomDataModule.vectorLabel1_2`, `CustomDataModule.vector1_3.minMaxState`, `CustomDataModule.vector1_3.scalar`, `CustomDataModule.vector1_3.minScalar`, `CustomDataModule.vector1_3.maxCurve`, `CustomDataModule.vector1_3.minCurve`, `CustomDataModule.vectorLabel1_3`

### ParticleSystem: 8: `wingroot_L/wing1_L/pod1_L/nozzle3/heat_haze_1`, `wingroot_L/wing1_L/pod1_L/nozzle4/heat_haze_1`, `wingroot_L/wing1_L/wing2_L/pod2_L/nozzle1/heat_haze_1`, `wingroot_L/wing1_L/wing2_L/pod2_L/nozzle2/heat_haze_1`, `wingroot_R/wing1_R/pod1_R/nozzle5/heat_haze_1`, `wingroot_R/wing1_R/pod1_R/nozzle6/heat_haze_1`, `wingroot_R/wing1_R/wing2_R/pod2_R/nozzle7/heat_haze_1`, `wingroot_R/wing1_R/wing2_R/pod2_R/nozzle8/heat_haze_1`

cloned from wingroot_L/engines_L/nozzles_L/nozzle1/heat_haze_1; 0 of 608 settings still the donor's.

### ParticleSystem: 2: `wingroot_L/wing1_L/wing2_L/wingtip_L/gearMount_OL/gearHinge_OL/gear_OL_sprung/gear_OL_swivel/gear_unsprung_OL/wheel_F_fx`, `wingroot_R/wing1_R/wing2_R/wingtip_R/gearMount_OR/gearHinge_OR/gear_OR_sprung/gear_OR_swivel/gear_unsprung_OR/wheel_F_fx`

copied from gearhinge_F/gear_F/gear_unsprung_F/wheel_F; 0 of 608 settings still the donor's.

### ParticleSystem: `wingroot_L/wing1_L/wing2_L/wingtip_L/navlight_L/navlight_L_effects`

moved from wingroot_L/wing1_L/wing2_L/wingtip_L/navlight_L/navlight_L_effects; 0 of 608 settings still the donor's.

### ParticleSystem: `wingroot_L/wing1_L/wing2_L/wingtip_L/wingtipvortex_L`

moved from wingroot_L/wing1_L/wing2_L/wingtip_L/wingtipvortex_L; 608 of 608 settings still the donor's.

`lengthInSec`, `simulationSpeed`, `stopAction`, `cullingMode`, `ringBufferMode`, `ringBufferLoopRange`, `emitterVelocityMode`, `looping`, `prewarm`, `playOnAwake`, `useUnscaledTime`, `autoRandomSeed`, `startDelay.minMaxState`, `startDelay.scalar`, `startDelay.minScalar`, `startDelay.maxCurve`, `startDelay.minCurve`, `moveWithTransform`, `moveWithCustomTransform`, `scalingMode`, `randomSeed`, `InitialModule.enabled`, `InitialModule.startLifetime.minMaxState`, `InitialModule.startLifetime.scalar`, `InitialModule.startLifetime.minScalar`, `InitialModule.startLifetime.maxCurve`, `InitialModule.startLifetime.minCurve`, `InitialModule.startSpeed.minMaxState`, `InitialModule.startSpeed.scalar`, `InitialModule.startSpeed.minScalar`, `InitialModule.startSpeed.maxCurve`, `InitialModule.startSpeed.minCurve`, `InitialModule.startColor.minMaxState`, `InitialModule.startColor.minColor`, `InitialModule.startColor.maxColor`, `InitialModule.startColor.maxGradient`, `InitialModule.startColor.minGradient`, `InitialModule.startSize.minMaxState`, `InitialModule.startSize.scalar`, `InitialModule.startSize.minScalar`, `InitialModule.startSize.maxCurve`, `InitialModule.startSize.minCurve`, `InitialModule.startSizeY.minMaxState`, `InitialModule.startSizeY.scalar`, `InitialModule.startSizeY.minScalar`, `InitialModule.startSizeY.maxCurve`, `InitialModule.startSizeY.minCurve`, `InitialModule.startSizeZ.minMaxState`, `InitialModule.startSizeZ.scalar`, `InitialModule.startSizeZ.minScalar`, `InitialModule.startSizeZ.maxCurve`, `InitialModule.startSizeZ.minCurve`, `InitialModule.startRotationX.minMaxState`, `InitialModule.startRotationX.scalar`, `InitialModule.startRotationX.minScalar`, `InitialModule.startRotationX.maxCurve`, `InitialModule.startRotationX.minCurve`, `InitialModule.startRotationY.minMaxState`, `InitialModule.startRotationY.scalar`, `InitialModule.startRotationY.minScalar`, `InitialModule.startRotationY.maxCurve`, `InitialModule.startRotationY.minCurve`, `InitialModule.startRotation.minMaxState`, `InitialModule.startRotation.scalar`, `InitialModule.startRotation.minScalar`, `InitialModule.startRotation.maxCurve`, `InitialModule.startRotation.minCurve`, `InitialModule.randomizeRotationDirection`, `InitialModule.gravitySource`, `InitialModule.maxNumParticles`, `InitialModule.customEmitterVelocity`, `InitialModule.size3D`, `InitialModule.rotation3D`, `InitialModule.gravityModifier.minMaxState`, `InitialModule.gravityModifier.scalar`, `InitialModule.gravityModifier.minScalar`, `InitialModule.gravityModifier.maxCurve`, `InitialModule.gravityModifier.minCurve`, `ShapeModule.enabled`, `ShapeModule.type`, `ShapeModule.angle`, `ShapeModule.length`, `ShapeModule.boxThickness`, `ShapeModule.radiusThickness`, `ShapeModule.donutRadius`, `ShapeModule.m_Position`, `ShapeModule.m_Rotation`, `ShapeModule.m_Scale`, `ShapeModule.placementMode`, `ShapeModule.m_MeshMaterialIndex`, `ShapeModule.m_MeshNormalOffset`, `ShapeModule.m_MeshSpawn.mode`, `ShapeModule.m_MeshSpawn.spread`, `ShapeModule.m_MeshSpawn.speed.minMaxState`, `ShapeModule.m_MeshSpawn.speed.scalar`, `ShapeModule.m_MeshSpawn.speed.minScalar`, `ShapeModule.m_MeshSpawn.speed.maxCurve`, `ShapeModule.m_MeshSpawn.speed.minCurve`, `ShapeModule.m_Mesh`, `ShapeModule.m_MeshRenderer`, `ShapeModule.m_SkinnedMeshRenderer`, `ShapeModule.m_Sprite`, `ShapeModule.m_SpriteRenderer`, `ShapeModule.m_UseMeshMaterialIndex`, `ShapeModule.m_UseMeshColors`, `ShapeModule.alignToDirection`, `ShapeModule.m_Texture`, `ShapeModule.m_TextureClipChannel`, `ShapeModule.m_TextureClipThreshold`, `ShapeModule.m_TextureUVChannel`, `ShapeModule.m_TextureColorAffectsParticles`, `ShapeModule.m_TextureAlphaAffectsParticles`, `ShapeModule.m_TextureBilinearFiltering`, `ShapeModule.randomDirectionAmount`, `ShapeModule.sphericalDirectionAmount`, `ShapeModule.randomPositionAmount`, `ShapeModule.radius.value`, `ShapeModule.radius.mode`, `ShapeModule.radius.spread`, `ShapeModule.radius.speed.minMaxState`, `ShapeModule.radius.speed.scalar`, `ShapeModule.radius.speed.minScalar`, `ShapeModule.radius.speed.maxCurve`, `ShapeModule.radius.speed.minCurve`, `ShapeModule.arc.value`, `ShapeModule.arc.mode`, `ShapeModule.arc.spread`, `ShapeModule.arc.speed.minMaxState`, `ShapeModule.arc.speed.scalar`, `ShapeModule.arc.speed.minScalar`, `ShapeModule.arc.speed.maxCurve`, `ShapeModule.arc.speed.minCurve`, `EmissionModule.enabled`, `EmissionModule.rateOverTime.minMaxState`, `EmissionModule.rateOverTime.scalar`, `EmissionModule.rateOverTime.minScalar`, `EmissionModule.rateOverTime.maxCurve`, `EmissionModule.rateOverTime.minCurve`, `EmissionModule.rateOverDistance.minMaxState`, `EmissionModule.rateOverDistance.scalar`, `EmissionModule.rateOverDistance.minScalar`, `EmissionModule.rateOverDistance.maxCurve`, `EmissionModule.rateOverDistance.minCurve`, `EmissionModule.m_BurstCount`, `EmissionModule.m_Bursts.Array.size`, `SizeModule.enabled`, `SizeModule.curve.minMaxState`, `SizeModule.curve.scalar`, `SizeModule.curve.minScalar`, `SizeModule.curve.maxCurve`, `SizeModule.curve.minCurve`, `SizeModule.y.minMaxState`, `SizeModule.y.scalar`, `SizeModule.y.minScalar`, `SizeModule.y.maxCurve`, `SizeModule.y.minCurve`, `SizeModule.z.minMaxState`, `SizeModule.z.scalar`, `SizeModule.z.minScalar`, `SizeModule.z.maxCurve`, `SizeModule.z.minCurve`, `SizeModule.separateAxes`, `RotationModule.enabled`, `RotationModule.x.minMaxState`, `RotationModule.x.scalar`, `RotationModule.x.minScalar`, `RotationModule.x.maxCurve`, `RotationModule.x.minCurve`, `RotationModule.y.minMaxState`, `RotationModule.y.scalar`, `RotationModule.y.minScalar`, `RotationModule.y.maxCurve`, `RotationModule.y.minCurve`, `RotationModule.curve.minMaxState`, `RotationModule.curve.scalar`, `RotationModule.curve.minScalar`, `RotationModule.curve.maxCurve`, `RotationModule.curve.minCurve`, `RotationModule.separateAxes`, `ColorModule.enabled`, `ColorModule.gradient.minMaxState`, `ColorModule.gradient.minColor`, `ColorModule.gradient.maxColor`, `ColorModule.gradient.maxGradient`, `ColorModule.gradient.minGradient`, `UVModule.enabled`, `UVModule.mode`, `UVModule.timeMode`, `UVModule.fps`, `UVModule.frameOverTime.minMaxState`, `UVModule.frameOverTime.scalar`, `UVModule.frameOverTime.minScalar`, `UVModule.frameOverTime.maxCurve`, `UVModule.frameOverTime.minCurve`, `UVModule.startFrame.minMaxState`, `UVModule.startFrame.scalar`, `UVModule.startFrame.minScalar`, `UVModule.startFrame.maxCurve`, `UVModule.startFrame.minCurve`, `UVModule.speedRange`, `UVModule.tilesX`, `UVModule.tilesY`, `UVModule.animationType`, `UVModule.rowIndex`, `UVModule.cycles`, `UVModule.uvChannelMask`, `UVModule.rowMode`, `UVModule.sprites.Array.size`, `UVModule.sprites[].sprite`, `UVModule.flipU`, `UVModule.flipV`, `VelocityModule.enabled`, `VelocityModule.x.minMaxState`, `VelocityModule.x.scalar`, `VelocityModule.x.minScalar`, `VelocityModule.x.maxCurve`, `VelocityModule.x.minCurve`, `VelocityModule.y.minMaxState`, `VelocityModule.y.scalar`, `VelocityModule.y.minScalar`, `VelocityModule.y.maxCurve`, `VelocityModule.y.minCurve`, `VelocityModule.z.minMaxState`, `VelocityModule.z.scalar`, `VelocityModule.z.minScalar`, `VelocityModule.z.maxCurve`, `VelocityModule.z.minCurve`, `VelocityModule.orbitalX.minMaxState`, `VelocityModule.orbitalX.scalar`, `VelocityModule.orbitalX.minScalar`, `VelocityModule.orbitalX.maxCurve`, `VelocityModule.orbitalX.minCurve`, `VelocityModule.orbitalY.minMaxState`, `VelocityModule.orbitalY.scalar`, `VelocityModule.orbitalY.minScalar`, `VelocityModule.orbitalY.maxCurve`, `VelocityModule.orbitalY.minCurve`, `VelocityModule.orbitalZ.minMaxState`, `VelocityModule.orbitalZ.scalar`, `VelocityModule.orbitalZ.minScalar`, `VelocityModule.orbitalZ.maxCurve`, `VelocityModule.orbitalZ.minCurve`, `VelocityModule.orbitalOffsetX.minMaxState`, `VelocityModule.orbitalOffsetX.scalar`, `VelocityModule.orbitalOffsetX.minScalar`, `VelocityModule.orbitalOffsetX.maxCurve`, `VelocityModule.orbitalOffsetX.minCurve`, `VelocityModule.orbitalOffsetY.minMaxState`, `VelocityModule.orbitalOffsetY.scalar`, `VelocityModule.orbitalOffsetY.minScalar`, `VelocityModule.orbitalOffsetY.maxCurve`, `VelocityModule.orbitalOffsetY.minCurve`, `VelocityModule.orbitalOffsetZ.minMaxState`, `VelocityModule.orbitalOffsetZ.scalar`, `VelocityModule.orbitalOffsetZ.minScalar`, `VelocityModule.orbitalOffsetZ.maxCurve`, `VelocityModule.orbitalOffsetZ.minCurve`, `VelocityModule.radial.minMaxState`, `VelocityModule.radial.scalar`, `VelocityModule.radial.minScalar`, `VelocityModule.radial.maxCurve`, `VelocityModule.radial.minCurve`, `VelocityModule.speedModifier.minMaxState`, `VelocityModule.speedModifier.scalar`, `VelocityModule.speedModifier.minScalar`, `VelocityModule.speedModifier.maxCurve`, `VelocityModule.speedModifier.minCurve`, `VelocityModule.inWorldSpace`, `InheritVelocityModule.enabled`, `InheritVelocityModule.m_Mode`, `InheritVelocityModule.m_Curve.minMaxState`, `InheritVelocityModule.m_Curve.scalar`, `InheritVelocityModule.m_Curve.minScalar`, `InheritVelocityModule.m_Curve.maxCurve`, `InheritVelocityModule.m_Curve.minCurve`, `LifetimeByEmitterSpeedModule.enabled`, `LifetimeByEmitterSpeedModule.m_Curve.minMaxState`, `LifetimeByEmitterSpeedModule.m_Curve.scalar`, `LifetimeByEmitterSpeedModule.m_Curve.minScalar`, `LifetimeByEmitterSpeedModule.m_Curve.maxCurve`, `LifetimeByEmitterSpeedModule.m_Curve.minCurve`, `LifetimeByEmitterSpeedModule.m_Range`, `ForceModule.enabled`, `ForceModule.x.minMaxState`, `ForceModule.x.scalar`, `ForceModule.x.minScalar`, `ForceModule.x.maxCurve`, `ForceModule.x.minCurve`, `ForceModule.y.minMaxState`, `ForceModule.y.scalar`, `ForceModule.y.minScalar`, `ForceModule.y.maxCurve`, `ForceModule.y.minCurve`, `ForceModule.z.minMaxState`, `ForceModule.z.scalar`, `ForceModule.z.minScalar`, `ForceModule.z.maxCurve`, `ForceModule.z.minCurve`, `ForceModule.inWorldSpace`, `ForceModule.randomizePerFrame`, `ExternalForcesModule.enabled`, `ExternalForcesModule.multiplierCurve.minMaxState`, `ExternalForcesModule.multiplierCurve.scalar`, `ExternalForcesModule.multiplierCurve.minScalar`, `ExternalForcesModule.multiplierCurve.maxCurve`, `ExternalForcesModule.multiplierCurve.minCurve`, `ExternalForcesModule.influenceFilter`, `ExternalForcesModule.influenceMask`, `ExternalForcesModule.influenceList.Array.size`, `ClampVelocityModule.enabled`, `ClampVelocityModule.x.minMaxState`, `ClampVelocityModule.x.scalar`, `ClampVelocityModule.x.minScalar`, `ClampVelocityModule.x.maxCurve`, `ClampVelocityModule.x.minCurve`, `ClampVelocityModule.y.minMaxState`, `ClampVelocityModule.y.scalar`, `ClampVelocityModule.y.minScalar`, `ClampVelocityModule.y.maxCurve`, `ClampVelocityModule.y.minCurve`, `ClampVelocityModule.z.minMaxState`, `ClampVelocityModule.z.scalar`, `ClampVelocityModule.z.minScalar`, `ClampVelocityModule.z.maxCurve`, `ClampVelocityModule.z.minCurve`, `ClampVelocityModule.magnitude.minMaxState`, `ClampVelocityModule.magnitude.scalar`, `ClampVelocityModule.magnitude.minScalar`, `ClampVelocityModule.magnitude.maxCurve`, `ClampVelocityModule.magnitude.minCurve`, `ClampVelocityModule.separateAxis`, `ClampVelocityModule.inWorldSpace`, `ClampVelocityModule.multiplyDragByParticleSize`, `ClampVelocityModule.multiplyDragByParticleVelocity`, `ClampVelocityModule.dampen`, `ClampVelocityModule.drag.minMaxState`, `ClampVelocityModule.drag.scalar`, `ClampVelocityModule.drag.minScalar`, `ClampVelocityModule.drag.maxCurve`, `ClampVelocityModule.drag.minCurve`, `NoiseModule.enabled`, `NoiseModule.strength.minMaxState`, `NoiseModule.strength.scalar`, `NoiseModule.strength.minScalar`, `NoiseModule.strength.maxCurve`, `NoiseModule.strength.minCurve`, `NoiseModule.strengthY.minMaxState`, `NoiseModule.strengthY.scalar`, `NoiseModule.strengthY.minScalar`, `NoiseModule.strengthY.maxCurve`, `NoiseModule.strengthY.minCurve`, `NoiseModule.strengthZ.minMaxState`, `NoiseModule.strengthZ.scalar`, `NoiseModule.strengthZ.minScalar`, `NoiseModule.strengthZ.maxCurve`, `NoiseModule.strengthZ.minCurve`, `NoiseModule.separateAxes`, `NoiseModule.frequency`, `NoiseModule.damping`, `NoiseModule.octaves`, `NoiseModule.octaveMultiplier`, `NoiseModule.octaveScale`, `NoiseModule.quality`, `NoiseModule.scrollSpeed.minMaxState`, `NoiseModule.scrollSpeed.scalar`, `NoiseModule.scrollSpeed.minScalar`, `NoiseModule.scrollSpeed.maxCurve`, `NoiseModule.scrollSpeed.minCurve`, `NoiseModule.remap.minMaxState`, `NoiseModule.remap.scalar`, `NoiseModule.remap.minScalar`, `NoiseModule.remap.maxCurve`, `NoiseModule.remap.minCurve`, `NoiseModule.remapY.minMaxState`, `NoiseModule.remapY.scalar`, `NoiseModule.remapY.minScalar`, `NoiseModule.remapY.maxCurve`, `NoiseModule.remapY.minCurve`, `NoiseModule.remapZ.minMaxState`, `NoiseModule.remapZ.scalar`, `NoiseModule.remapZ.minScalar`, `NoiseModule.remapZ.maxCurve`, `NoiseModule.remapZ.minCurve`, `NoiseModule.remapEnabled`, `NoiseModule.positionAmount.minMaxState`, `NoiseModule.positionAmount.scalar`, `NoiseModule.positionAmount.minScalar`, `NoiseModule.positionAmount.maxCurve`, `NoiseModule.positionAmount.minCurve`, `NoiseModule.rotationAmount.minMaxState`, `NoiseModule.rotationAmount.scalar`, `NoiseModule.rotationAmount.minScalar`, `NoiseModule.rotationAmount.maxCurve`, `NoiseModule.rotationAmount.minCurve`, `NoiseModule.sizeAmount.minMaxState`, `NoiseModule.sizeAmount.scalar`, `NoiseModule.sizeAmount.minScalar`, `NoiseModule.sizeAmount.maxCurve`, `NoiseModule.sizeAmount.minCurve`, `SizeBySpeedModule.enabled`, `SizeBySpeedModule.curve.minMaxState`, `SizeBySpeedModule.curve.scalar`, `SizeBySpeedModule.curve.minScalar`, `SizeBySpeedModule.curve.maxCurve`, `SizeBySpeedModule.curve.minCurve`, `SizeBySpeedModule.y.minMaxState`, `SizeBySpeedModule.y.scalar`, `SizeBySpeedModule.y.minScalar`, `SizeBySpeedModule.y.maxCurve`, `SizeBySpeedModule.y.minCurve`, `SizeBySpeedModule.z.minMaxState`, `SizeBySpeedModule.z.scalar`, `SizeBySpeedModule.z.minScalar`, `SizeBySpeedModule.z.maxCurve`, `SizeBySpeedModule.z.minCurve`, `SizeBySpeedModule.range`, `SizeBySpeedModule.separateAxes`, `RotationBySpeedModule.enabled`, `RotationBySpeedModule.x.minMaxState`, `RotationBySpeedModule.x.scalar`, `RotationBySpeedModule.x.minScalar`, `RotationBySpeedModule.x.maxCurve`, `RotationBySpeedModule.x.minCurve`, `RotationBySpeedModule.y.minMaxState`, `RotationBySpeedModule.y.scalar`, `RotationBySpeedModule.y.minScalar`, `RotationBySpeedModule.y.maxCurve`, `RotationBySpeedModule.y.minCurve`, `RotationBySpeedModule.curve.minMaxState`, `RotationBySpeedModule.curve.scalar`, `RotationBySpeedModule.curve.minScalar`, `RotationBySpeedModule.curve.maxCurve`, `RotationBySpeedModule.curve.minCurve`, `RotationBySpeedModule.separateAxes`, `RotationBySpeedModule.range`, `ColorBySpeedModule.enabled`, `ColorBySpeedModule.gradient.minMaxState`, `ColorBySpeedModule.gradient.minColor`, `ColorBySpeedModule.gradient.maxColor`, `ColorBySpeedModule.gradient.maxGradient`, `ColorBySpeedModule.gradient.minGradient`, `ColorBySpeedModule.range`, `CollisionModule.enabled`, `CollisionModule.type`, `CollisionModule.collisionMode`, `CollisionModule.colliderForce`, `CollisionModule.multiplyColliderForceByParticleSize`, `CollisionModule.multiplyColliderForceByParticleSpeed`, `CollisionModule.multiplyColliderForceByCollisionAngle`, `CollisionModule.m_Planes.Array.size`, `CollisionModule.m_Dampen.minMaxState`, `CollisionModule.m_Dampen.scalar`, `CollisionModule.m_Dampen.minScalar`, `CollisionModule.m_Dampen.maxCurve`, `CollisionModule.m_Dampen.minCurve`, `CollisionModule.m_Bounce.minMaxState`, `CollisionModule.m_Bounce.scalar`, `CollisionModule.m_Bounce.minScalar`, `CollisionModule.m_Bounce.maxCurve`, `CollisionModule.m_Bounce.minCurve`, `CollisionModule.m_EnergyLossOnCollision.minMaxState`, `CollisionModule.m_EnergyLossOnCollision.scalar`, `CollisionModule.m_EnergyLossOnCollision.minScalar`, `CollisionModule.m_EnergyLossOnCollision.maxCurve`, `CollisionModule.m_EnergyLossOnCollision.minCurve`, `CollisionModule.minKillSpeed`, `CollisionModule.maxKillSpeed`, `CollisionModule.radiusScale`, `CollisionModule.collidesWith`, `CollisionModule.maxCollisionShapes`, `CollisionModule.quality`, `CollisionModule.voxelSize`, `CollisionModule.collisionMessages`, `CollisionModule.collidesWithDynamic`, `CollisionModule.interiorCollisions`, `TriggerModule.enabled`, `TriggerModule.inside`, `TriggerModule.outside`, `TriggerModule.enter`, `TriggerModule.exit`, `TriggerModule.colliderQueryMode`, `TriggerModule.radiusScale`, `TriggerModule.primitives.Array.size`, `SubModule.enabled`, `SubModule.subEmitters.Array.size`, `SubModule.subEmitters[].emitter`, `SubModule.subEmitters[].type`, `SubModule.subEmitters[].properties`, `SubModule.subEmitters[].emitProbability`, `LightsModule.enabled`, `LightsModule.ratio`, `LightsModule.light`, `LightsModule.randomDistribution`, `LightsModule.color`, `LightsModule.range`, `LightsModule.intensity`, `LightsModule.rangeCurve.minMaxState`, `LightsModule.rangeCurve.scalar`, `LightsModule.rangeCurve.minScalar`, `LightsModule.rangeCurve.maxCurve`, `LightsModule.rangeCurve.minCurve`, `LightsModule.intensityCurve.minMaxState`, `LightsModule.intensityCurve.scalar`, `LightsModule.intensityCurve.minScalar`, `LightsModule.intensityCurve.maxCurve`, `LightsModule.intensityCurve.minCurve`, `LightsModule.maxLights`, `TrailModule.enabled`, `TrailModule.mode`, `TrailModule.ratio`, `TrailModule.lifetime.minMaxState`, `TrailModule.lifetime.scalar`, `TrailModule.lifetime.minScalar`, `TrailModule.lifetime.maxCurve`, `TrailModule.lifetime.minCurve`, `TrailModule.minVertexDistance`, `TrailModule.textureMode`, `TrailModule.textureScale`, `TrailModule.ribbonCount`, `TrailModule.shadowBias`, `TrailModule.worldSpace`, `TrailModule.dieWithParticles`, `TrailModule.sizeAffectsWidth`, `TrailModule.sizeAffectsLifetime`, `TrailModule.inheritParticleColor`, `TrailModule.generateLightingData`, `TrailModule.splitSubEmitterRibbons`, `TrailModule.attachRibbonsToTransform`, `TrailModule.colorOverLifetime.minMaxState`, `TrailModule.colorOverLifetime.minColor`, `TrailModule.colorOverLifetime.maxColor`, `TrailModule.colorOverLifetime.maxGradient`, `TrailModule.colorOverLifetime.minGradient`, `TrailModule.widthOverTrail.minMaxState`, `TrailModule.widthOverTrail.scalar`, `TrailModule.widthOverTrail.minScalar`, `TrailModule.widthOverTrail.maxCurve`, `TrailModule.widthOverTrail.minCurve`, `TrailModule.colorOverTrail.minMaxState`, `TrailModule.colorOverTrail.minColor`, `TrailModule.colorOverTrail.maxColor`, `TrailModule.colorOverTrail.maxGradient`, `TrailModule.colorOverTrail.minGradient`, `CustomDataModule.enabled`, `CustomDataModule.mode0`, `CustomDataModule.vectorComponentCount0`, `CustomDataModule.color0.minMaxState`, `CustomDataModule.color0.minColor`, `CustomDataModule.color0.maxColor`, `CustomDataModule.color0.maxGradient`, `CustomDataModule.color0.minGradient`, `CustomDataModule.colorLabel0`, `CustomDataModule.vector0_0.minMaxState`, `CustomDataModule.vector0_0.scalar`, `CustomDataModule.vector0_0.minScalar`, `CustomDataModule.vector0_0.maxCurve`, `CustomDataModule.vector0_0.minCurve`, `CustomDataModule.vectorLabel0_0`, `CustomDataModule.vector0_1.minMaxState`, `CustomDataModule.vector0_1.scalar`, `CustomDataModule.vector0_1.minScalar`, `CustomDataModule.vector0_1.maxCurve`, `CustomDataModule.vector0_1.minCurve`, `CustomDataModule.vectorLabel0_1`, `CustomDataModule.vector0_2.minMaxState`, `CustomDataModule.vector0_2.scalar`, `CustomDataModule.vector0_2.minScalar`, `CustomDataModule.vector0_2.maxCurve`, `CustomDataModule.vector0_2.minCurve`, `CustomDataModule.vectorLabel0_2`, `CustomDataModule.vector0_3.minMaxState`, `CustomDataModule.vector0_3.scalar`, `CustomDataModule.vector0_3.minScalar`, `CustomDataModule.vector0_3.maxCurve`, `CustomDataModule.vector0_3.minCurve`, `CustomDataModule.vectorLabel0_3`, `CustomDataModule.mode1`, `CustomDataModule.vectorComponentCount1`, `CustomDataModule.color1.minMaxState`, `CustomDataModule.color1.minColor`, `CustomDataModule.color1.maxColor`, `CustomDataModule.color1.maxGradient`, `CustomDataModule.color1.minGradient`, `CustomDataModule.colorLabel1`, `CustomDataModule.vector1_0.minMaxState`, `CustomDataModule.vector1_0.scalar`, `CustomDataModule.vector1_0.minScalar`, `CustomDataModule.vector1_0.maxCurve`, `CustomDataModule.vector1_0.minCurve`, `CustomDataModule.vectorLabel1_0`, `CustomDataModule.vector1_1.minMaxState`, `CustomDataModule.vector1_1.scalar`, `CustomDataModule.vector1_1.minScalar`, `CustomDataModule.vector1_1.maxCurve`, `CustomDataModule.vector1_1.minCurve`, `CustomDataModule.vectorLabel1_1`, `CustomDataModule.vector1_2.minMaxState`, `CustomDataModule.vector1_2.scalar`, `CustomDataModule.vector1_2.minScalar`, `CustomDataModule.vector1_2.maxCurve`, `CustomDataModule.vector1_2.minCurve`, `CustomDataModule.vectorLabel1_2`, `CustomDataModule.vector1_3.minMaxState`, `CustomDataModule.vector1_3.scalar`, `CustomDataModule.vector1_3.minScalar`, `CustomDataModule.vector1_3.maxCurve`, `CustomDataModule.vector1_3.minCurve`, `CustomDataModule.vectorLabel1_3`

### ParticleSystem: `wingroot_R/wing1_R/wing2_R/wingtip_R/navlight_R/navlight_R_effects`

moved from wingroot_R/wing1_R/wing2_R/wingtip_R/navlight_R/navlight_R_effects; 0 of 608 settings still the donor's.

### ParticleSystem: `wingroot_R/wing1_R/wing2_R/wingtip_R/wingtipvortex_R`

moved from wingroot_R/wing1_R/wing2_R/wingtip_R/wingtipvortex_R; 608 of 608 settings still the donor's.

`lengthInSec`, `simulationSpeed`, `stopAction`, `cullingMode`, `ringBufferMode`, `ringBufferLoopRange`, `emitterVelocityMode`, `looping`, `prewarm`, `playOnAwake`, `useUnscaledTime`, `autoRandomSeed`, `startDelay.minMaxState`, `startDelay.scalar`, `startDelay.minScalar`, `startDelay.maxCurve`, `startDelay.minCurve`, `moveWithTransform`, `moveWithCustomTransform`, `scalingMode`, `randomSeed`, `InitialModule.enabled`, `InitialModule.startLifetime.minMaxState`, `InitialModule.startLifetime.scalar`, `InitialModule.startLifetime.minScalar`, `InitialModule.startLifetime.maxCurve`, `InitialModule.startLifetime.minCurve`, `InitialModule.startSpeed.minMaxState`, `InitialModule.startSpeed.scalar`, `InitialModule.startSpeed.minScalar`, `InitialModule.startSpeed.maxCurve`, `InitialModule.startSpeed.minCurve`, `InitialModule.startColor.minMaxState`, `InitialModule.startColor.minColor`, `InitialModule.startColor.maxColor`, `InitialModule.startColor.maxGradient`, `InitialModule.startColor.minGradient`, `InitialModule.startSize.minMaxState`, `InitialModule.startSize.scalar`, `InitialModule.startSize.minScalar`, `InitialModule.startSize.maxCurve`, `InitialModule.startSize.minCurve`, `InitialModule.startSizeY.minMaxState`, `InitialModule.startSizeY.scalar`, `InitialModule.startSizeY.minScalar`, `InitialModule.startSizeY.maxCurve`, `InitialModule.startSizeY.minCurve`, `InitialModule.startSizeZ.minMaxState`, `InitialModule.startSizeZ.scalar`, `InitialModule.startSizeZ.minScalar`, `InitialModule.startSizeZ.maxCurve`, `InitialModule.startSizeZ.minCurve`, `InitialModule.startRotationX.minMaxState`, `InitialModule.startRotationX.scalar`, `InitialModule.startRotationX.minScalar`, `InitialModule.startRotationX.maxCurve`, `InitialModule.startRotationX.minCurve`, `InitialModule.startRotationY.minMaxState`, `InitialModule.startRotationY.scalar`, `InitialModule.startRotationY.minScalar`, `InitialModule.startRotationY.maxCurve`, `InitialModule.startRotationY.minCurve`, `InitialModule.startRotation.minMaxState`, `InitialModule.startRotation.scalar`, `InitialModule.startRotation.minScalar`, `InitialModule.startRotation.maxCurve`, `InitialModule.startRotation.minCurve`, `InitialModule.randomizeRotationDirection`, `InitialModule.gravitySource`, `InitialModule.maxNumParticles`, `InitialModule.customEmitterVelocity`, `InitialModule.size3D`, `InitialModule.rotation3D`, `InitialModule.gravityModifier.minMaxState`, `InitialModule.gravityModifier.scalar`, `InitialModule.gravityModifier.minScalar`, `InitialModule.gravityModifier.maxCurve`, `InitialModule.gravityModifier.minCurve`, `ShapeModule.enabled`, `ShapeModule.type`, `ShapeModule.angle`, `ShapeModule.length`, `ShapeModule.boxThickness`, `ShapeModule.radiusThickness`, `ShapeModule.donutRadius`, `ShapeModule.m_Position`, `ShapeModule.m_Rotation`, `ShapeModule.m_Scale`, `ShapeModule.placementMode`, `ShapeModule.m_MeshMaterialIndex`, `ShapeModule.m_MeshNormalOffset`, `ShapeModule.m_MeshSpawn.mode`, `ShapeModule.m_MeshSpawn.spread`, `ShapeModule.m_MeshSpawn.speed.minMaxState`, `ShapeModule.m_MeshSpawn.speed.scalar`, `ShapeModule.m_MeshSpawn.speed.minScalar`, `ShapeModule.m_MeshSpawn.speed.maxCurve`, `ShapeModule.m_MeshSpawn.speed.minCurve`, `ShapeModule.m_Mesh`, `ShapeModule.m_MeshRenderer`, `ShapeModule.m_SkinnedMeshRenderer`, `ShapeModule.m_Sprite`, `ShapeModule.m_SpriteRenderer`, `ShapeModule.m_UseMeshMaterialIndex`, `ShapeModule.m_UseMeshColors`, `ShapeModule.alignToDirection`, `ShapeModule.m_Texture`, `ShapeModule.m_TextureClipChannel`, `ShapeModule.m_TextureClipThreshold`, `ShapeModule.m_TextureUVChannel`, `ShapeModule.m_TextureColorAffectsParticles`, `ShapeModule.m_TextureAlphaAffectsParticles`, `ShapeModule.m_TextureBilinearFiltering`, `ShapeModule.randomDirectionAmount`, `ShapeModule.sphericalDirectionAmount`, `ShapeModule.randomPositionAmount`, `ShapeModule.radius.value`, `ShapeModule.radius.mode`, `ShapeModule.radius.spread`, `ShapeModule.radius.speed.minMaxState`, `ShapeModule.radius.speed.scalar`, `ShapeModule.radius.speed.minScalar`, `ShapeModule.radius.speed.maxCurve`, `ShapeModule.radius.speed.minCurve`, `ShapeModule.arc.value`, `ShapeModule.arc.mode`, `ShapeModule.arc.spread`, `ShapeModule.arc.speed.minMaxState`, `ShapeModule.arc.speed.scalar`, `ShapeModule.arc.speed.minScalar`, `ShapeModule.arc.speed.maxCurve`, `ShapeModule.arc.speed.minCurve`, `EmissionModule.enabled`, `EmissionModule.rateOverTime.minMaxState`, `EmissionModule.rateOverTime.scalar`, `EmissionModule.rateOverTime.minScalar`, `EmissionModule.rateOverTime.maxCurve`, `EmissionModule.rateOverTime.minCurve`, `EmissionModule.rateOverDistance.minMaxState`, `EmissionModule.rateOverDistance.scalar`, `EmissionModule.rateOverDistance.minScalar`, `EmissionModule.rateOverDistance.maxCurve`, `EmissionModule.rateOverDistance.minCurve`, `EmissionModule.m_BurstCount`, `EmissionModule.m_Bursts.Array.size`, `SizeModule.enabled`, `SizeModule.curve.minMaxState`, `SizeModule.curve.scalar`, `SizeModule.curve.minScalar`, `SizeModule.curve.maxCurve`, `SizeModule.curve.minCurve`, `SizeModule.y.minMaxState`, `SizeModule.y.scalar`, `SizeModule.y.minScalar`, `SizeModule.y.maxCurve`, `SizeModule.y.minCurve`, `SizeModule.z.minMaxState`, `SizeModule.z.scalar`, `SizeModule.z.minScalar`, `SizeModule.z.maxCurve`, `SizeModule.z.minCurve`, `SizeModule.separateAxes`, `RotationModule.enabled`, `RotationModule.x.minMaxState`, `RotationModule.x.scalar`, `RotationModule.x.minScalar`, `RotationModule.x.maxCurve`, `RotationModule.x.minCurve`, `RotationModule.y.minMaxState`, `RotationModule.y.scalar`, `RotationModule.y.minScalar`, `RotationModule.y.maxCurve`, `RotationModule.y.minCurve`, `RotationModule.curve.minMaxState`, `RotationModule.curve.scalar`, `RotationModule.curve.minScalar`, `RotationModule.curve.maxCurve`, `RotationModule.curve.minCurve`, `RotationModule.separateAxes`, `ColorModule.enabled`, `ColorModule.gradient.minMaxState`, `ColorModule.gradient.minColor`, `ColorModule.gradient.maxColor`, `ColorModule.gradient.maxGradient`, `ColorModule.gradient.minGradient`, `UVModule.enabled`, `UVModule.mode`, `UVModule.timeMode`, `UVModule.fps`, `UVModule.frameOverTime.minMaxState`, `UVModule.frameOverTime.scalar`, `UVModule.frameOverTime.minScalar`, `UVModule.frameOverTime.maxCurve`, `UVModule.frameOverTime.minCurve`, `UVModule.startFrame.minMaxState`, `UVModule.startFrame.scalar`, `UVModule.startFrame.minScalar`, `UVModule.startFrame.maxCurve`, `UVModule.startFrame.minCurve`, `UVModule.speedRange`, `UVModule.tilesX`, `UVModule.tilesY`, `UVModule.animationType`, `UVModule.rowIndex`, `UVModule.cycles`, `UVModule.uvChannelMask`, `UVModule.rowMode`, `UVModule.sprites.Array.size`, `UVModule.sprites[].sprite`, `UVModule.flipU`, `UVModule.flipV`, `VelocityModule.enabled`, `VelocityModule.x.minMaxState`, `VelocityModule.x.scalar`, `VelocityModule.x.minScalar`, `VelocityModule.x.maxCurve`, `VelocityModule.x.minCurve`, `VelocityModule.y.minMaxState`, `VelocityModule.y.scalar`, `VelocityModule.y.minScalar`, `VelocityModule.y.maxCurve`, `VelocityModule.y.minCurve`, `VelocityModule.z.minMaxState`, `VelocityModule.z.scalar`, `VelocityModule.z.minScalar`, `VelocityModule.z.maxCurve`, `VelocityModule.z.minCurve`, `VelocityModule.orbitalX.minMaxState`, `VelocityModule.orbitalX.scalar`, `VelocityModule.orbitalX.minScalar`, `VelocityModule.orbitalX.maxCurve`, `VelocityModule.orbitalX.minCurve`, `VelocityModule.orbitalY.minMaxState`, `VelocityModule.orbitalY.scalar`, `VelocityModule.orbitalY.minScalar`, `VelocityModule.orbitalY.maxCurve`, `VelocityModule.orbitalY.minCurve`, `VelocityModule.orbitalZ.minMaxState`, `VelocityModule.orbitalZ.scalar`, `VelocityModule.orbitalZ.minScalar`, `VelocityModule.orbitalZ.maxCurve`, `VelocityModule.orbitalZ.minCurve`, `VelocityModule.orbitalOffsetX.minMaxState`, `VelocityModule.orbitalOffsetX.scalar`, `VelocityModule.orbitalOffsetX.minScalar`, `VelocityModule.orbitalOffsetX.maxCurve`, `VelocityModule.orbitalOffsetX.minCurve`, `VelocityModule.orbitalOffsetY.minMaxState`, `VelocityModule.orbitalOffsetY.scalar`, `VelocityModule.orbitalOffsetY.minScalar`, `VelocityModule.orbitalOffsetY.maxCurve`, `VelocityModule.orbitalOffsetY.minCurve`, `VelocityModule.orbitalOffsetZ.minMaxState`, `VelocityModule.orbitalOffsetZ.scalar`, `VelocityModule.orbitalOffsetZ.minScalar`, `VelocityModule.orbitalOffsetZ.maxCurve`, `VelocityModule.orbitalOffsetZ.minCurve`, `VelocityModule.radial.minMaxState`, `VelocityModule.radial.scalar`, `VelocityModule.radial.minScalar`, `VelocityModule.radial.maxCurve`, `VelocityModule.radial.minCurve`, `VelocityModule.speedModifier.minMaxState`, `VelocityModule.speedModifier.scalar`, `VelocityModule.speedModifier.minScalar`, `VelocityModule.speedModifier.maxCurve`, `VelocityModule.speedModifier.minCurve`, `VelocityModule.inWorldSpace`, `InheritVelocityModule.enabled`, `InheritVelocityModule.m_Mode`, `InheritVelocityModule.m_Curve.minMaxState`, `InheritVelocityModule.m_Curve.scalar`, `InheritVelocityModule.m_Curve.minScalar`, `InheritVelocityModule.m_Curve.maxCurve`, `InheritVelocityModule.m_Curve.minCurve`, `LifetimeByEmitterSpeedModule.enabled`, `LifetimeByEmitterSpeedModule.m_Curve.minMaxState`, `LifetimeByEmitterSpeedModule.m_Curve.scalar`, `LifetimeByEmitterSpeedModule.m_Curve.minScalar`, `LifetimeByEmitterSpeedModule.m_Curve.maxCurve`, `LifetimeByEmitterSpeedModule.m_Curve.minCurve`, `LifetimeByEmitterSpeedModule.m_Range`, `ForceModule.enabled`, `ForceModule.x.minMaxState`, `ForceModule.x.scalar`, `ForceModule.x.minScalar`, `ForceModule.x.maxCurve`, `ForceModule.x.minCurve`, `ForceModule.y.minMaxState`, `ForceModule.y.scalar`, `ForceModule.y.minScalar`, `ForceModule.y.maxCurve`, `ForceModule.y.minCurve`, `ForceModule.z.minMaxState`, `ForceModule.z.scalar`, `ForceModule.z.minScalar`, `ForceModule.z.maxCurve`, `ForceModule.z.minCurve`, `ForceModule.inWorldSpace`, `ForceModule.randomizePerFrame`, `ExternalForcesModule.enabled`, `ExternalForcesModule.multiplierCurve.minMaxState`, `ExternalForcesModule.multiplierCurve.scalar`, `ExternalForcesModule.multiplierCurve.minScalar`, `ExternalForcesModule.multiplierCurve.maxCurve`, `ExternalForcesModule.multiplierCurve.minCurve`, `ExternalForcesModule.influenceFilter`, `ExternalForcesModule.influenceMask`, `ExternalForcesModule.influenceList.Array.size`, `ClampVelocityModule.enabled`, `ClampVelocityModule.x.minMaxState`, `ClampVelocityModule.x.scalar`, `ClampVelocityModule.x.minScalar`, `ClampVelocityModule.x.maxCurve`, `ClampVelocityModule.x.minCurve`, `ClampVelocityModule.y.minMaxState`, `ClampVelocityModule.y.scalar`, `ClampVelocityModule.y.minScalar`, `ClampVelocityModule.y.maxCurve`, `ClampVelocityModule.y.minCurve`, `ClampVelocityModule.z.minMaxState`, `ClampVelocityModule.z.scalar`, `ClampVelocityModule.z.minScalar`, `ClampVelocityModule.z.maxCurve`, `ClampVelocityModule.z.minCurve`, `ClampVelocityModule.magnitude.minMaxState`, `ClampVelocityModule.magnitude.scalar`, `ClampVelocityModule.magnitude.minScalar`, `ClampVelocityModule.magnitude.maxCurve`, `ClampVelocityModule.magnitude.minCurve`, `ClampVelocityModule.separateAxis`, `ClampVelocityModule.inWorldSpace`, `ClampVelocityModule.multiplyDragByParticleSize`, `ClampVelocityModule.multiplyDragByParticleVelocity`, `ClampVelocityModule.dampen`, `ClampVelocityModule.drag.minMaxState`, `ClampVelocityModule.drag.scalar`, `ClampVelocityModule.drag.minScalar`, `ClampVelocityModule.drag.maxCurve`, `ClampVelocityModule.drag.minCurve`, `NoiseModule.enabled`, `NoiseModule.strength.minMaxState`, `NoiseModule.strength.scalar`, `NoiseModule.strength.minScalar`, `NoiseModule.strength.maxCurve`, `NoiseModule.strength.minCurve`, `NoiseModule.strengthY.minMaxState`, `NoiseModule.strengthY.scalar`, `NoiseModule.strengthY.minScalar`, `NoiseModule.strengthY.maxCurve`, `NoiseModule.strengthY.minCurve`, `NoiseModule.strengthZ.minMaxState`, `NoiseModule.strengthZ.scalar`, `NoiseModule.strengthZ.minScalar`, `NoiseModule.strengthZ.maxCurve`, `NoiseModule.strengthZ.minCurve`, `NoiseModule.separateAxes`, `NoiseModule.frequency`, `NoiseModule.damping`, `NoiseModule.octaves`, `NoiseModule.octaveMultiplier`, `NoiseModule.octaveScale`, `NoiseModule.quality`, `NoiseModule.scrollSpeed.minMaxState`, `NoiseModule.scrollSpeed.scalar`, `NoiseModule.scrollSpeed.minScalar`, `NoiseModule.scrollSpeed.maxCurve`, `NoiseModule.scrollSpeed.minCurve`, `NoiseModule.remap.minMaxState`, `NoiseModule.remap.scalar`, `NoiseModule.remap.minScalar`, `NoiseModule.remap.maxCurve`, `NoiseModule.remap.minCurve`, `NoiseModule.remapY.minMaxState`, `NoiseModule.remapY.scalar`, `NoiseModule.remapY.minScalar`, `NoiseModule.remapY.maxCurve`, `NoiseModule.remapY.minCurve`, `NoiseModule.remapZ.minMaxState`, `NoiseModule.remapZ.scalar`, `NoiseModule.remapZ.minScalar`, `NoiseModule.remapZ.maxCurve`, `NoiseModule.remapZ.minCurve`, `NoiseModule.remapEnabled`, `NoiseModule.positionAmount.minMaxState`, `NoiseModule.positionAmount.scalar`, `NoiseModule.positionAmount.minScalar`, `NoiseModule.positionAmount.maxCurve`, `NoiseModule.positionAmount.minCurve`, `NoiseModule.rotationAmount.minMaxState`, `NoiseModule.rotationAmount.scalar`, `NoiseModule.rotationAmount.minScalar`, `NoiseModule.rotationAmount.maxCurve`, `NoiseModule.rotationAmount.minCurve`, `NoiseModule.sizeAmount.minMaxState`, `NoiseModule.sizeAmount.scalar`, `NoiseModule.sizeAmount.minScalar`, `NoiseModule.sizeAmount.maxCurve`, `NoiseModule.sizeAmount.minCurve`, `SizeBySpeedModule.enabled`, `SizeBySpeedModule.curve.minMaxState`, `SizeBySpeedModule.curve.scalar`, `SizeBySpeedModule.curve.minScalar`, `SizeBySpeedModule.curve.maxCurve`, `SizeBySpeedModule.curve.minCurve`, `SizeBySpeedModule.y.minMaxState`, `SizeBySpeedModule.y.scalar`, `SizeBySpeedModule.y.minScalar`, `SizeBySpeedModule.y.maxCurve`, `SizeBySpeedModule.y.minCurve`, `SizeBySpeedModule.z.minMaxState`, `SizeBySpeedModule.z.scalar`, `SizeBySpeedModule.z.minScalar`, `SizeBySpeedModule.z.maxCurve`, `SizeBySpeedModule.z.minCurve`, `SizeBySpeedModule.range`, `SizeBySpeedModule.separateAxes`, `RotationBySpeedModule.enabled`, `RotationBySpeedModule.x.minMaxState`, `RotationBySpeedModule.x.scalar`, `RotationBySpeedModule.x.minScalar`, `RotationBySpeedModule.x.maxCurve`, `RotationBySpeedModule.x.minCurve`, `RotationBySpeedModule.y.minMaxState`, `RotationBySpeedModule.y.scalar`, `RotationBySpeedModule.y.minScalar`, `RotationBySpeedModule.y.maxCurve`, `RotationBySpeedModule.y.minCurve`, `RotationBySpeedModule.curve.minMaxState`, `RotationBySpeedModule.curve.scalar`, `RotationBySpeedModule.curve.minScalar`, `RotationBySpeedModule.curve.maxCurve`, `RotationBySpeedModule.curve.minCurve`, `RotationBySpeedModule.separateAxes`, `RotationBySpeedModule.range`, `ColorBySpeedModule.enabled`, `ColorBySpeedModule.gradient.minMaxState`, `ColorBySpeedModule.gradient.minColor`, `ColorBySpeedModule.gradient.maxColor`, `ColorBySpeedModule.gradient.maxGradient`, `ColorBySpeedModule.gradient.minGradient`, `ColorBySpeedModule.range`, `CollisionModule.enabled`, `CollisionModule.type`, `CollisionModule.collisionMode`, `CollisionModule.colliderForce`, `CollisionModule.multiplyColliderForceByParticleSize`, `CollisionModule.multiplyColliderForceByParticleSpeed`, `CollisionModule.multiplyColliderForceByCollisionAngle`, `CollisionModule.m_Planes.Array.size`, `CollisionModule.m_Dampen.minMaxState`, `CollisionModule.m_Dampen.scalar`, `CollisionModule.m_Dampen.minScalar`, `CollisionModule.m_Dampen.maxCurve`, `CollisionModule.m_Dampen.minCurve`, `CollisionModule.m_Bounce.minMaxState`, `CollisionModule.m_Bounce.scalar`, `CollisionModule.m_Bounce.minScalar`, `CollisionModule.m_Bounce.maxCurve`, `CollisionModule.m_Bounce.minCurve`, `CollisionModule.m_EnergyLossOnCollision.minMaxState`, `CollisionModule.m_EnergyLossOnCollision.scalar`, `CollisionModule.m_EnergyLossOnCollision.minScalar`, `CollisionModule.m_EnergyLossOnCollision.maxCurve`, `CollisionModule.m_EnergyLossOnCollision.minCurve`, `CollisionModule.minKillSpeed`, `CollisionModule.maxKillSpeed`, `CollisionModule.radiusScale`, `CollisionModule.collidesWith`, `CollisionModule.maxCollisionShapes`, `CollisionModule.quality`, `CollisionModule.voxelSize`, `CollisionModule.collisionMessages`, `CollisionModule.collidesWithDynamic`, `CollisionModule.interiorCollisions`, `TriggerModule.enabled`, `TriggerModule.inside`, `TriggerModule.outside`, `TriggerModule.enter`, `TriggerModule.exit`, `TriggerModule.colliderQueryMode`, `TriggerModule.radiusScale`, `TriggerModule.primitives.Array.size`, `SubModule.enabled`, `SubModule.subEmitters.Array.size`, `SubModule.subEmitters[].emitter`, `SubModule.subEmitters[].type`, `SubModule.subEmitters[].properties`, `SubModule.subEmitters[].emitProbability`, `LightsModule.enabled`, `LightsModule.ratio`, `LightsModule.light`, `LightsModule.randomDistribution`, `LightsModule.color`, `LightsModule.range`, `LightsModule.intensity`, `LightsModule.rangeCurve.minMaxState`, `LightsModule.rangeCurve.scalar`, `LightsModule.rangeCurve.minScalar`, `LightsModule.rangeCurve.maxCurve`, `LightsModule.rangeCurve.minCurve`, `LightsModule.intensityCurve.minMaxState`, `LightsModule.intensityCurve.scalar`, `LightsModule.intensityCurve.minScalar`, `LightsModule.intensityCurve.maxCurve`, `LightsModule.intensityCurve.minCurve`, `LightsModule.maxLights`, `TrailModule.enabled`, `TrailModule.mode`, `TrailModule.ratio`, `TrailModule.lifetime.minMaxState`, `TrailModule.lifetime.scalar`, `TrailModule.lifetime.minScalar`, `TrailModule.lifetime.maxCurve`, `TrailModule.lifetime.minCurve`, `TrailModule.minVertexDistance`, `TrailModule.textureMode`, `TrailModule.textureScale`, `TrailModule.ribbonCount`, `TrailModule.shadowBias`, `TrailModule.worldSpace`, `TrailModule.dieWithParticles`, `TrailModule.sizeAffectsWidth`, `TrailModule.sizeAffectsLifetime`, `TrailModule.inheritParticleColor`, `TrailModule.generateLightingData`, `TrailModule.splitSubEmitterRibbons`, `TrailModule.attachRibbonsToTransform`, `TrailModule.colorOverLifetime.minMaxState`, `TrailModule.colorOverLifetime.minColor`, `TrailModule.colorOverLifetime.maxColor`, `TrailModule.colorOverLifetime.maxGradient`, `TrailModule.colorOverLifetime.minGradient`, `TrailModule.widthOverTrail.minMaxState`, `TrailModule.widthOverTrail.scalar`, `TrailModule.widthOverTrail.minScalar`, `TrailModule.widthOverTrail.maxCurve`, `TrailModule.widthOverTrail.minCurve`, `TrailModule.colorOverTrail.minMaxState`, `TrailModule.colorOverTrail.minColor`, `TrailModule.colorOverTrail.maxColor`, `TrailModule.colorOverTrail.maxGradient`, `TrailModule.colorOverTrail.minGradient`, `CustomDataModule.enabled`, `CustomDataModule.mode0`, `CustomDataModule.vectorComponentCount0`, `CustomDataModule.color0.minMaxState`, `CustomDataModule.color0.minColor`, `CustomDataModule.color0.maxColor`, `CustomDataModule.color0.maxGradient`, `CustomDataModule.color0.minGradient`, `CustomDataModule.colorLabel0`, `CustomDataModule.vector0_0.minMaxState`, `CustomDataModule.vector0_0.scalar`, `CustomDataModule.vector0_0.minScalar`, `CustomDataModule.vector0_0.maxCurve`, `CustomDataModule.vector0_0.minCurve`, `CustomDataModule.vectorLabel0_0`, `CustomDataModule.vector0_1.minMaxState`, `CustomDataModule.vector0_1.scalar`, `CustomDataModule.vector0_1.minScalar`, `CustomDataModule.vector0_1.maxCurve`, `CustomDataModule.vector0_1.minCurve`, `CustomDataModule.vectorLabel0_1`, `CustomDataModule.vector0_2.minMaxState`, `CustomDataModule.vector0_2.scalar`, `CustomDataModule.vector0_2.minScalar`, `CustomDataModule.vector0_2.maxCurve`, `CustomDataModule.vector0_2.minCurve`, `CustomDataModule.vectorLabel0_2`, `CustomDataModule.vector0_3.minMaxState`, `CustomDataModule.vector0_3.scalar`, `CustomDataModule.vector0_3.minScalar`, `CustomDataModule.vector0_3.maxCurve`, `CustomDataModule.vector0_3.minCurve`, `CustomDataModule.vectorLabel0_3`, `CustomDataModule.mode1`, `CustomDataModule.vectorComponentCount1`, `CustomDataModule.color1.minMaxState`, `CustomDataModule.color1.minColor`, `CustomDataModule.color1.maxColor`, `CustomDataModule.color1.maxGradient`, `CustomDataModule.color1.minGradient`, `CustomDataModule.colorLabel1`, `CustomDataModule.vector1_0.minMaxState`, `CustomDataModule.vector1_0.scalar`, `CustomDataModule.vector1_0.minScalar`, `CustomDataModule.vector1_0.maxCurve`, `CustomDataModule.vector1_0.minCurve`, `CustomDataModule.vectorLabel1_0`, `CustomDataModule.vector1_1.minMaxState`, `CustomDataModule.vector1_1.scalar`, `CustomDataModule.vector1_1.minScalar`, `CustomDataModule.vector1_1.maxCurve`, `CustomDataModule.vector1_1.minCurve`, `CustomDataModule.vectorLabel1_1`, `CustomDataModule.vector1_2.minMaxState`, `CustomDataModule.vector1_2.scalar`, `CustomDataModule.vector1_2.minScalar`, `CustomDataModule.vector1_2.maxCurve`, `CustomDataModule.vector1_2.minCurve`, `CustomDataModule.vectorLabel1_2`, `CustomDataModule.vector1_3.minMaxState`, `CustomDataModule.vector1_3.scalar`, `CustomDataModule.vector1_3.minScalar`, `CustomDataModule.vector1_3.maxCurve`, `CustomDataModule.vector1_3.minCurve`, `CustomDataModule.vectorLabel1_3`

### ParticleSystemRenderer: `contactSparks`

moved from contactSparks; 82 of 82 settings still the donor's.

`m_CastShadows`, `m_ReceiveShadows`, `m_DynamicOccludee`, `m_StaticShadowCaster`, `m_MotionVectors`, `m_LightProbeUsage`, `m_ReflectionProbeUsage`, `m_RayTracingMode`, `m_RayTraceProcedural`, `m_RayTracingAccelStructBuildFlagsOverride`, `m_RayTracingAccelStructBuildFlags`, `m_SmallMeshCulling`, `m_ForceMeshLod`, `m_MeshLodSelectionBias`, `m_RenderingLayerMask`, `m_RendererPriority`, `m_LightmapIndex`, `m_LightmapIndexDynamic`, `m_LightmapTilingOffset`, `m_LightmapTilingOffsetDynamic`, `m_Materials.Array.size`, `m_Materials[]`, `m_StaticBatchInfo.firstSubMesh`, `m_StaticBatchInfo.subMeshCount`, `m_StaticBatchRoot`, `m_ProbeAnchor`, `m_LightProbeVolumeOverride`, `m_ScaleInLightmap`, `m_ReceiveGI`, `m_PreserveUVs`, `m_IgnoreNormalsForChartDetection`, `m_ImportantGI`, `m_StitchLightmapSeams`, `m_SelectedEditorRenderState`, `m_MinimumChartSize`, `m_AutoUVMaxDistance`, `m_AutoUVMaxAngle`, `m_LightmapParameters`, `m_GlobalIlluminationMeshLod`, `m_SortingLayerID`, `m_SortingLayer`, `m_SortingOrder`, `m_MaskInteraction`, `m_RenderMode`, `m_MeshDistribution`, `m_SortMode`, `m_MinParticleSize`, `m_MaxParticleSize`, `m_CameraVelocityScale`, `m_VelocityScale`, `m_LengthScale`, `m_SortingFudge`, `m_NormalDirection`, `m_ShadowBias`, `m_RenderAlignment`, `m_Pivot`, `m_Flip`, `m_EnableGPUInstancing`, `m_ApplyActiveColorSpace`, `m_AllowRoll`, `m_FreeformStretching`, `m_RotateWithStretchDirection`, `m_UseCustomVertexStreams`, `m_VertexStreams.Array.size`, `m_VertexStreams[] x4`, `m_UseCustomTrailVertexStreams`, `m_TrailVertexStreams.Array.size`, `m_TrailVertexStreams[] x4`, `m_Mesh`, `m_Mesh1`, `m_Mesh2`, `m_Mesh3`, `m_MeshWeighting`, `m_MeshWeighting1`, `m_MeshWeighting2`, `m_MeshWeighting3`

### ParticleSystemRenderer: 4: `fuselage_F/gearHinge_FL/gear_FL_sprung/gear_FL_swivel/gear_unsprung_FL/wheel_LF_fx`, `fuselage_F/gearHinge_FR/gear_FR_sprung/gear_FR_swivel/gear_unsprung_FR/wheel_LF_fx`, `gearHinge_RL/gear_RL_sprung/gear_RL_swivel/gear_unsprung_RL/wheel_LF_fx`, `gearHinge_RR/gear_RR_sprung/gear_RR_swivel/gear_unsprung_RR/wheel_LF_fx`

copied from gearbay_L/gearMount_L/gearHinge_L/gear_L/gear_unsprung_L/bogey/wheel_LF; 0 of 82 settings still the donor's.

### ParticleSystemRenderer: `vaporCone`

moved from vaporCone; 83 of 83 settings still the donor's.

`m_CastShadows`, `m_ReceiveShadows`, `m_DynamicOccludee`, `m_StaticShadowCaster`, `m_MotionVectors`, `m_LightProbeUsage`, `m_ReflectionProbeUsage`, `m_RayTracingMode`, `m_RayTraceProcedural`, `m_RayTracingAccelStructBuildFlagsOverride`, `m_RayTracingAccelStructBuildFlags`, `m_SmallMeshCulling`, `m_ForceMeshLod`, `m_MeshLodSelectionBias`, `m_RenderingLayerMask`, `m_RendererPriority`, `m_LightmapIndex`, `m_LightmapIndexDynamic`, `m_LightmapTilingOffset`, `m_LightmapTilingOffsetDynamic`, `m_Materials.Array.size`, `m_Materials[]`, `m_StaticBatchInfo.firstSubMesh`, `m_StaticBatchInfo.subMeshCount`, `m_StaticBatchRoot`, `m_ProbeAnchor`, `m_LightProbeVolumeOverride`, `m_ScaleInLightmap`, `m_ReceiveGI`, `m_PreserveUVs`, `m_IgnoreNormalsForChartDetection`, `m_ImportantGI`, `m_StitchLightmapSeams`, `m_SelectedEditorRenderState`, `m_MinimumChartSize`, `m_AutoUVMaxDistance`, `m_AutoUVMaxAngle`, `m_LightmapParameters`, `m_GlobalIlluminationMeshLod`, `m_SortingLayerID`, `m_SortingLayer`, `m_SortingOrder`, `m_MaskInteraction`, `m_RenderMode`, `m_MeshDistribution`, `m_SortMode`, `m_MinParticleSize`, `m_MaxParticleSize`, `m_CameraVelocityScale`, `m_VelocityScale`, `m_LengthScale`, `m_SortingFudge`, `m_NormalDirection`, `m_ShadowBias`, `m_RenderAlignment`, `m_Pivot`, `m_Flip`, `m_EnableGPUInstancing`, `m_ApplyActiveColorSpace`, `m_AllowRoll`, `m_FreeformStretching`, `m_RotateWithStretchDirection`, `m_UseCustomVertexStreams`, `m_VertexStreams.Array.size`, `m_VertexStreams[] x5`, `m_UseCustomTrailVertexStreams`, `m_TrailVertexStreams.Array.size`, `m_TrailVertexStreams[] x4`, `m_Mesh`, `m_Mesh1`, `m_Mesh2`, `m_Mesh3`, `m_MeshWeighting`, `m_MeshWeighting1`, `m_MeshWeighting2`, `m_MeshWeighting3`

### ParticleSystemRenderer: 8: `wingroot_L/wing1_L/pod1_L/nozzle3/heat_haze_1`, `wingroot_L/wing1_L/pod1_L/nozzle4/heat_haze_1`, `wingroot_L/wing1_L/wing2_L/pod2_L/nozzle1/heat_haze_1`, `wingroot_L/wing1_L/wing2_L/pod2_L/nozzle2/heat_haze_1`, `wingroot_R/wing1_R/pod1_R/nozzle5/heat_haze_1`, `wingroot_R/wing1_R/pod1_R/nozzle6/heat_haze_1`, `wingroot_R/wing1_R/wing2_R/pod2_R/nozzle7/heat_haze_1`, `wingroot_R/wing1_R/wing2_R/pod2_R/nozzle8/heat_haze_1`

cloned from wingroot_L/engines_L/nozzles_L/nozzle1/heat_haze_1; 0 of 82 settings still the donor's.

### ParticleSystemRenderer: 2: `wingroot_L/wing1_L/wing2_L/wingtip_L/gearMount_OL/gearHinge_OL/gear_OL_sprung/gear_OL_swivel/gear_unsprung_OL/wheel_F_fx`, `wingroot_R/wing1_R/wing2_R/wingtip_R/gearMount_OR/gearHinge_OR/gear_OR_sprung/gear_OR_swivel/gear_unsprung_OR/wheel_F_fx`

copied from gearhinge_F/gear_F/gear_unsprung_F/wheel_F; 0 of 82 settings still the donor's.

### ParticleSystemRenderer: `wingroot_L/wing1_L/wing2_L/wingtip_L/navlight_L/navlight_L_effects`

moved from wingroot_L/wing1_L/wing2_L/wingtip_L/navlight_L/navlight_L_effects; 0 of 82 settings still the donor's.

### ParticleSystemRenderer: `wingroot_L/wing1_L/wing2_L/wingtip_L/wingtipvortex_L`

moved from wingroot_L/wing1_L/wing2_L/wingtip_L/wingtipvortex_L; 83 of 83 settings still the donor's.

`m_CastShadows`, `m_ReceiveShadows`, `m_DynamicOccludee`, `m_StaticShadowCaster`, `m_MotionVectors`, `m_LightProbeUsage`, `m_ReflectionProbeUsage`, `m_RayTracingMode`, `m_RayTraceProcedural`, `m_RayTracingAccelStructBuildFlagsOverride`, `m_RayTracingAccelStructBuildFlags`, `m_SmallMeshCulling`, `m_ForceMeshLod`, `m_MeshLodSelectionBias`, `m_RenderingLayerMask`, `m_RendererPriority`, `m_LightmapIndex`, `m_LightmapIndexDynamic`, `m_LightmapTilingOffset`, `m_LightmapTilingOffsetDynamic`, `m_Materials.Array.size`, `m_Materials[] x2`, `m_StaticBatchInfo.firstSubMesh`, `m_StaticBatchInfo.subMeshCount`, `m_StaticBatchRoot`, `m_ProbeAnchor`, `m_LightProbeVolumeOverride`, `m_ScaleInLightmap`, `m_ReceiveGI`, `m_PreserveUVs`, `m_IgnoreNormalsForChartDetection`, `m_ImportantGI`, `m_StitchLightmapSeams`, `m_SelectedEditorRenderState`, `m_MinimumChartSize`, `m_AutoUVMaxDistance`, `m_AutoUVMaxAngle`, `m_LightmapParameters`, `m_GlobalIlluminationMeshLod`, `m_SortingLayerID`, `m_SortingLayer`, `m_SortingOrder`, `m_MaskInteraction`, `m_RenderMode`, `m_MeshDistribution`, `m_SortMode`, `m_MinParticleSize`, `m_MaxParticleSize`, `m_CameraVelocityScale`, `m_VelocityScale`, `m_LengthScale`, `m_SortingFudge`, `m_NormalDirection`, `m_ShadowBias`, `m_RenderAlignment`, `m_Pivot`, `m_Flip`, `m_EnableGPUInstancing`, `m_ApplyActiveColorSpace`, `m_AllowRoll`, `m_FreeformStretching`, `m_RotateWithStretchDirection`, `m_UseCustomVertexStreams`, `m_VertexStreams.Array.size`, `m_VertexStreams[] x4`, `m_UseCustomTrailVertexStreams`, `m_TrailVertexStreams.Array.size`, `m_TrailVertexStreams[] x4`, `m_Mesh`, `m_Mesh1`, `m_Mesh2`, `m_Mesh3`, `m_MeshWeighting`, `m_MeshWeighting1`, `m_MeshWeighting2`, `m_MeshWeighting3`

### ParticleSystemRenderer: `wingroot_R/wing1_R/wing2_R/wingtip_R/navlight_R/navlight_R_effects`

moved from wingroot_R/wing1_R/wing2_R/wingtip_R/navlight_R/navlight_R_effects; 0 of 82 settings still the donor's.

### ParticleSystemRenderer: `wingroot_R/wing1_R/wing2_R/wingtip_R/wingtipvortex_R`

moved from wingroot_R/wing1_R/wing2_R/wingtip_R/wingtipvortex_R; 83 of 83 settings still the donor's.

`m_CastShadows`, `m_ReceiveShadows`, `m_DynamicOccludee`, `m_StaticShadowCaster`, `m_MotionVectors`, `m_LightProbeUsage`, `m_ReflectionProbeUsage`, `m_RayTracingMode`, `m_RayTraceProcedural`, `m_RayTracingAccelStructBuildFlagsOverride`, `m_RayTracingAccelStructBuildFlags`, `m_SmallMeshCulling`, `m_ForceMeshLod`, `m_MeshLodSelectionBias`, `m_RenderingLayerMask`, `m_RendererPriority`, `m_LightmapIndex`, `m_LightmapIndexDynamic`, `m_LightmapTilingOffset`, `m_LightmapTilingOffsetDynamic`, `m_Materials.Array.size`, `m_Materials[] x2`, `m_StaticBatchInfo.firstSubMesh`, `m_StaticBatchInfo.subMeshCount`, `m_StaticBatchRoot`, `m_ProbeAnchor`, `m_LightProbeVolumeOverride`, `m_ScaleInLightmap`, `m_ReceiveGI`, `m_PreserveUVs`, `m_IgnoreNormalsForChartDetection`, `m_ImportantGI`, `m_StitchLightmapSeams`, `m_SelectedEditorRenderState`, `m_MinimumChartSize`, `m_AutoUVMaxDistance`, `m_AutoUVMaxAngle`, `m_LightmapParameters`, `m_GlobalIlluminationMeshLod`, `m_SortingLayerID`, `m_SortingLayer`, `m_SortingOrder`, `m_MaskInteraction`, `m_RenderMode`, `m_MeshDistribution`, `m_SortMode`, `m_MinParticleSize`, `m_MaxParticleSize`, `m_CameraVelocityScale`, `m_VelocityScale`, `m_LengthScale`, `m_SortingFudge`, `m_NormalDirection`, `m_ShadowBias`, `m_RenderAlignment`, `m_Pivot`, `m_Flip`, `m_EnableGPUInstancing`, `m_ApplyActiveColorSpace`, `m_AllowRoll`, `m_FreeformStretching`, `m_RotateWithStretchDirection`, `m_UseCustomVertexStreams`, `m_VertexStreams.Array.size`, `m_VertexStreams[] x4`, `m_UseCustomTrailVertexStreams`, `m_TrailVertexStreams.Array.size`, `m_TrailVertexStreams[] x4`, `m_Mesh`, `m_Mesh1`, `m_Mesh2`, `m_Mesh3`, `m_MeshWeighting`, `m_MeshWeighting1`, `m_MeshWeighting2`, `m_MeshWeighting3`

### Pilot: 3: `fuselage_F/cockpit/EWO`, `fuselage_F/cockpit/RadarNav`, `fuselage_F/cockpit/Navigator`

cloned from fuselage_F/fuselage_FF/cockpit/WSO; 2 of 13 settings still the donor's.

`category`, `escapePoint`

### Pilot: `fuselage_F/cockpit/Pilot`

moved from fuselage_F/fuselage_FF/cockpit/Pilot; 2 of 13 settings still the donor's.

`category`, `escapePoint`

### Pilot: `fuselage_F/cockpit/WSO`

moved from fuselage_F/fuselage_FF/cockpit/WSO; 2 of 13 settings still the donor's.

`category`, `escapePoint`

### PowerSupply: ``

copied from (root); 0 of 8 settings still the donor's.

### Radar: `fuselage_F/cockpit/nose_sensors`

copied from fuselage_F/fuselage_FF/nose; 0 of 17 settings still the donor's.

### RadarJammer: ``

copied from (root); 1 of 11 settings still the donor's.

`extraGenPower`

### RadarLocator: `fuselage_F/cockpit/nose_sensors`

copied from fuselage_F/fuselage_FF/nose; 0 of 2 settings still the donor's.

### Rigidbody: ``

copied from (root); 1 of 15 settings still the donor's.

`m_LinearDamping`

### SetGlobalParticles: ``

copied from (root); 0 of 1 settings still the donor's.

### SkinnedMeshRenderer: 3: `fuselage_F/cockpit/EWO/pilot/pilot`, `fuselage_F/cockpit/RadarNav/pilot/pilot`, `fuselage_F/cockpit/Navigator/pilot/pilot`

cloned from fuselage_F/fuselage_FF/cockpit/WSO/pilot/pilot; 0 of 51 settings still the donor's.

### SkinnedMeshRenderer: `fuselage_F/cockpit/Pilot/pilot/pilot`

moved from fuselage_F/fuselage_FF/cockpit/Pilot/pilot/pilot; 0 of 51 settings still the donor's.

### SkinnedMeshRenderer: `fuselage_F/cockpit/WSO/pilot/pilot`

moved from fuselage_F/fuselage_FF/cockpit/WSO/pilot/pilot; 0 of 51 settings still the donor's.

### TacScreenAudioSource: `fuselage_F/cockpit/cockpit_int/TacScreenAudioSource`

moved from fuselage_F/fuselage_FF/cockpit/cockpit_int/TacScreenAudioSource; 0 of 0 settings still the donor's.

### TargetCam: `fuselage_F/cockpit/nose_sensors`

copied from fuselage_F/fuselage_FF/nose; 0 of 3 settings still the donor's.

### TargetDetector: ``

copied from (root); 0 of 9 settings still the donor's.

### Turbofan: 4: `wingroot_L/wing1_L/pod1_L/engine3`, `wingroot_L/wing1_L/wing2_L/pod2_L/engine1`, `wingroot_R/wing1_R/pod1_R/engine5`, `wingroot_R/wing1_R/wing2_R/pod2_R/engine7`

cloned from wingroot_L/engines_L/engine1; 8 of 41 settings still the donor's.

`interiorSpoolSound`, `exteriorSpoolSound`, `turbineAudioVolume`, `rotators.Array.size`, `reverseThrustEfficiency`, `reverseThrustRate`, `reverseThrustTransform`, `reverseThrustAnimators.Array.size`

### Turbofan: 4: `wingroot_L/wing1_L/pod1_L/engine4`, `wingroot_L/wing1_L/wing2_L/pod2_L/engine2`, `wingroot_R/wing1_R/pod1_R/engine6`, `wingroot_R/wing1_R/wing2_R/pod2_R/engine8`

cloned from wingroot_L/engines_L/engine1; 7 of 41 settings still the donor's.

`interiorSpoolSound`, `exteriorSpoolSound`, `rotators.Array.size`, `reverseThrustEfficiency`, `reverseThrustRate`, `reverseThrustTransform`, `reverseThrustAnimators.Array.size`

### UniversalAdditionalLightData: `wingroot_L/wing1_L/wing2_L/wingtip_L/navlight_L/navlight_L_effects`

moved from wingroot_L/wing1_L/wing2_L/wingtip_L/navlight_L/navlight_L_effects; 0 of 13 settings still the donor's.

### UniversalAdditionalLightData: `wingroot_R/wing1_R/wing2_R/wingtip_R/navlight_R/navlight_R_effects`

moved from wingroot_R/wing1_R/wing2_R/wingtip_R/navlight_R/navlight_R_effects; 0 of 13 settings still the donor's.

### VaporEffect: ``

copied from (root); 0 of 33 settings still the donor's.

### WeaponManager: `fuselage_F/cockpit`

copied from fuselage_F/fuselage_FF/cockpit; 0 of 130 settings still the donor's.

## Aircraft parameters: donor values

3 of 239 settings still the donor's.

`physicalHUDExtras`, `turningRadius`, `lowFuelThreshold`

## Aircraft definition: donor values

11 of 57 settings still the donor's.

`typeIdentity.surface`, `typeIdentity.air`, `typeIdentity.missile`, `roleIdentity.antiSurface`, `leadershipPriority`, `positionOrder`, `WorkshopTag`, `RichPresenceOverride`, `impactTolerance`, `IgnoreSubmergeDamage`, `ShowInEncyclopedia`

## Game assets used

Blueprinter swaps these placeholders for the game's own assets at load. Some are the donor bomber's own (names
starting fastBomber1 / FastBomber1); the rest are shared by the game's aircraft.

- **AnimatorController: PilotController**: pilot (Animator)
- **AudioClip: bulletImpact_interior**: B52 (AeroPart); cockpit (AeroPart); elevator_L (AeroPart); elevator_R (AeroPart); flap1_L (AeroPart); flap1_R (AeroPart); and 22 more
- **AudioClip: canopyJettison**: cockpit (AeroPart)
- **AudioClip: capacitor**: B52 (AudioSource)
- **AudioClip: engine1Fire**: engine1 (Turbofan); engine2 (Turbofan); engine3 (Turbofan); engine4 (Turbofan); engine5 (Turbofan); engine6 (Turbofan); and 2 more
- **AudioClip: flare1**: B52 (FlareEjector)
- **AudioClip: gearfold**: gear_FL_sprung (LandingGear); gear_FR_sprung (LandingGear); gear_OL_sprung (LandingGear); gear_OR_sprung (LandingGear); gear_RL_sprung (LandingGear); gear_RR_sprung (LandingGear)
- **AudioClip: jammer**: B52 (RadarJammer)
- **AudioClip: Jet_Beef1_Turbine**: engine1 (AudioSource); engine2 (AudioSource); engine3 (AudioSource); engine4 (AudioSource); engine5 (AudioSource); engine6 (AudioSource); and 2 more
- **AudioClip: Jet_Beef1_Turbine_Air**: B52 (Aircraft)
- **AudioClip: Jet_Beef2_Afterburner_Distant**: AircraftAudio (AudioSource)
- **AudioClip: Jet_Beef2_Exhaust_Low**: AircraftAudio (AudioSource)
- **AudioClip: Jet_Beef2_Turbine_Air_Cockpit**: AircraftAudio (AudioSource); B52 (Aircraft)
- **AudioClip: Jet_Big_Turbine**: engine1 (Turbofan); engine2 (Turbofan); engine3 (Turbofan); engine4 (Turbofan); engine5 (Turbofan); engine6 (Turbofan); and 2 more
- **AudioClip: Jet_Boris_Exhaust_High**: AircraftAudio (AudioSource)
- **AudioClip: Jet_Boris_Turbine_Cockpit**: engine1 (Turbofan); engine2 (Turbofan); engine3 (Turbofan); engine4 (Turbofan); engine5 (Turbofan); engine6 (Turbofan); and 2 more
- **AudioClip: Jet_Bougie_Afterburner**: nozzle1 (AudioSource); nozzle2 (AudioSource); nozzle3 (AudioSource); nozzle4 (AudioSource); nozzle5 (AudioSource); nozzle6 (AudioSource); and 2 more
- **AudioClip: Jet_Common_Afterburner_Distant**: nozzle1 (AudioSource); nozzle2 (AudioSource); nozzle3 (AudioSource); nozzle4 (AudioSource); nozzle5 (AudioSource); nozzle6 (AudioSource); and 2 more
- **AudioClip: Jet_Common2_Turbine**: engine1 (AudioSource); engine2 (AudioSource); engine3 (AudioSource); engine4 (AudioSource); engine5 (AudioSource); engine6 (AudioSource); and 2 more
- **AudioClip: Jet_Dark_Distant_Front**: AircraftAudio (AudioSource)
- **AudioClip: Jet_Dark_Front**: AircraftAudio (AudioSource)
- **AudioClip: latch1**: gear_FL_sprung (LandingGear); gear_FR_sprung (LandingGear); gear_OL_sprung (LandingGear); gear_OR_sprung (LandingGear); gear_RL_sprung (LandingGear); gear_RR_sprung (LandingGear)
- **AudioClip: metal_tear1**: elevator_L (AeroPart); elevator_R (AeroPart); flap1_L (AeroPart); flap1_R (AeroPart); flap2_L (AeroPart); flap2_R (AeroPart); and 21 more
- **AudioClip: RampSmallCloseStop**: bayDoor_RL_fx (AudioSource)
- **AudioClip: runway scrape**: B52 (Aircraft)
- **AudioClip: terrain**: cockpit_int (CockpitWarningLights)
- **AudioClip: weaponBayClose050s**: bayDoorHinge_L2 (BayDoor); bayDoorHinge_R2 (BayDoor)
- **AudioClip: weaponBayOpen050s**: bayDoorHinge_L2 (BayDoor); bayDoorHinge_R2 (BayDoor)
- **AudioClip: wheelRollingRoad**: wheel_F_fx (AudioSource); wheel_LR_fx (AudioSource)
- **AudioMixerController: MasterAudioMixer**: AircraftAudio (AudioSource); B52 (AudioSource); bayDoor_RL_fx (AudioSource); engine1 (AudioSource); engine2 (AudioSource); engine3 (AudioSource); and 16 more
- **Avatar: pilotAvatar**: pilot (Animator)
- **GameObject: fire_med**: tank_B52 (FuelTank); tank_fuselage_F (FuelTank); tank_fuselage_R (FuelTank); tank_wing1_L (FuelTank); tank_wing1_R (FuelTank); tank_wing2_L (FuelTank); and 5 more
- **GameObject: fireball_large**: tank_B52 (FuelTank); tank_fuselage_F (FuelTank); tank_fuselage_R (FuelTank)
- **GameObject: fireball_medium**: tank_wing1_L (FuelTank); tank_wing1_R (FuelTank); tank_wing2_L (FuelTank); tank_wing2_R (FuelTank); tank_wingroot_L (FuelTank); tank_wingroot_R (FuelTank); and 2 more
- **GameObject: fuelLeak**: tank_B52 (FuelTank); tank_fuselage_F (FuelTank); tank_fuselage_R (FuelTank); tank_wing1_L (FuelTank); tank_wing1_R (FuelTank); tank_wing2_L (FuelTank); and 5 more
- **GameObject: IRFlare**: B52 (FlareEjector)
- **GameObject: tacScreen_fastBomber1**: cockpit_int (Cockpit)
- **GameObject: turbineFIre**: nozzle1 (JetNozzle); nozzle2 (JetNozzle); nozzle3 (JetNozzle); nozzle4 (JetNozzle); nozzle5 (JetNozzle); nozzle6 (JetNozzle); and 2 more
- **Material: FastBomber1_glass**: cockpit (MeshRenderer); cockpit_LoD (MeshRenderer)
- **Material: HeatDistortion**: heat_haze_1 (ParticleSystemRenderer)
- **Material: light_green_off**: navlight_R (MeshRenderer)
- **Material: light_red_off**: navlight_L (MeshRenderer)
- **Material: lights_green_nav**: navlight_R_effects (ParticleSystemRenderer)
- **Material: lights_red_nav**: navlight_L_effects (ParticleSystemRenderer)
- **Material: navlight_L**: B52 (NavLights)
- **Material: navlight_R**: B52 (NavLights)
- **Material: pilot**: pilot (SkinnedMeshRenderer)
- **Material: smoke_background**: contrails (ParticleSystemRenderer)
- **Material: smoke_foreground**: wheel_F_fx (ParticleSystemRenderer); wheel_LF_fx (ParticleSystemRenderer)
- **Material: smoke_midground_turbulent_light**: vaporCone (ParticleSystemRenderer)
- **Material: smokeRibbonScatter**: wingtipvortex_L (ParticleSystemRenderer); wingtipvortex_R (ParticleSystemRenderer)
- **Material: sparks**: contactSparks (ParticleSystemRenderer)
- **Material: TerrainWarningLight**: terrainWarningLight (MeshRenderer)
- **Mesh: pilot**: pilot (SkinnedMeshRenderer)
- **MonoBehaviour: FastBomber1**: B52 (Aircraft)
- **PhysicsMaterial: Metal**: B52 (MeshCollider); cockpit (MeshCollider); EjectionSeat (BoxCollider); elevator_L (MeshCollider); elevator_R (MeshCollider); flap1_L (MeshCollider); and 23 more
- **Sprite: weaponicon_flares**: B52 (FlareEjector)
- **Sprite: weaponicon_radarJammer**: B52 (RadarJammer)
