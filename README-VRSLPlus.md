# VR-Stage-Lighting-plus

## Notice
This is mostly just a fork of [VR-Stage-Lighting](https://github.com/AcChosen/VR-Stage-Lighting) but with my own changes

> [!CAUTION]
> Please do not import this package into your project if you have original VRSL installed, IT WILL CONFLICT!<br>
> MAKE SURE TO BACKUP YOUR PROJECT BEFORE DOING ANYTHING!<br>
> This is mostly experimental but feel free to try it out!

---

## Changes
- It mostly contains some code cleanup, though partial, I didn't touch everything, did not refactor things I want to.<br>
- Also uses Binary encoding made by [Micca](https://github.com/micksam7). Code used from [micksam7/VRC-MDMX](https://github.com/micksam7/VRC-MDMX/tree/main/BinaryGridnode)
- Now it has a prefab that uses [u-Kotovsky/LUTBeams](https://u-kotovsky.github.io/LUTBeams/) (original creator is [Torvid21](https://github.com/Torvid21), I only made VPM-compatible fork.)
- new UI panel that fits VideoTXL style (very much based on VideoTXL)

---

## Supported packages
Currently supported packages:
 - [u-Kotovsky/VRSL-GPUReadBack](https://github.com/u-Kotovsky/VRSL-GPUReadBack) [Get thru VPM](https://u-kotovsky.github.io/VRSL-GPUReadBack/)

---

## Dependencies
-  [u-Kotovsky/LUTBeams](https://github.com/u-Kotovsky/LUTBeams) [Get thru VPM](https://u-kotovsky.github.io/LUTBeams/) 

---

## Setup
- [Add this fork to VPM](https://u-kotovsky.github.io/VR-Stage-Lighting-plus/) It uses same name as VRSL for somewhat backwards compatibility of package managers. New releases currently appear as `2.9.x-alphaX`
- Install LUTBeam VPM from [u-Kotovsky/LUTBeams](https://u-kotovsky.github.io/LUTBeams/) (fork made for VPM package)
- `Add ControlPanel through GameObject/VRSL/Local Control Panel`
- Assign video texture to `videoSampleTexture` property in Local Control Panel.
 - This setup mostly meant for 1920x1080 so other resolutions probably won't work right
 - and there's no other ways to put gridnode (probably for the best)
- Once you put all your fixtures and assigned channels to them, make sure to save your work, open VRSL/Fixture Texture Baker, select all your fixtures and click Bake! It will generate a Parameters mapping texture

## Parameters mapping
We use it to tell shader where coarse, fine, ultra or uber is. It is mainly used so that fixtures don't need to bother converting these values themselves, readability, proper smoothing and snapping values.
 - You can read texture map as 
  - Red: Coarse (Same index)
  - Green: Fine (Index + 1)
  - Blue: Ultra (Index + 2) (Not implemented)
  - Alpha: Uber (Index + 3) (Not implemented, unused for now, defaults to 1 for readability)
