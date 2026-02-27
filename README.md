# 3D Animation – Space Shuttle Simulation

## Demo

https://youtu.be/AtoAH83LEMU

## Project Overview
This project implements a space shuttle animation using Unity, with fully procedural 3D models. The animation showcases:

- Takeoff from Earth with thrusters, flames, and particle effects.
- Randomised asteroid dodging with lateral tilts or barrel rolls.
- Approach to the Moon with landing gear deployment.
- Appearance of Saturn with orbiting particles around its rings.
- Procedural flames and shaders for thrusters.
- Procedurally generated asteroids with proper UV mapping.

## Tasks and Features

### Scripts & Folders

| Script(s) | Description | Folder |
|-----------|------------|--------|
| LaunchPlatform | Launch platform and ground | Extras |
| CameraAnimator | Camera | Extras |
| SkyManager | Background colour transition | Extras |
| BackgroundFade, ParallaxLayer | Background transition | Background |
| SpaceshipMaker, SpaceshipAnimator | Spaceship | Spaceship |
| SpaceshipAnimator | Spawning planets | Spaceship |
| SpaceshipMaker, LandingGear | Landing gear | Spaceship |
| SpaceshipMaker, Thruster, Thruster Animator | Thrusters | Spaceship |
| FlameAnimator, ThrusterFlameShader | Thruster flame | Flame |
| SaturnMaker | Saturn | Planets |
| AsteroidMaker, AsteroidAnimator | Asteroids | Asteroids |

### Procedural Asteroids
- Asteroids consist of procedurally generated meshes with at least six non-coplanar polygons.
- Manually calculated UV coordinates for accurate texture mapping.
- Applied a detailed asteroid texture.

### Procedural Thruster Flames
- Created using custom mesh (`CreateFlame` in `SpaceshipMaker`) and shader (`ThrusterFlameShader`).
- Shader features:
  - Gradient from base to tip with adjustable colors, animated to mimic Mach diamonds.
  - Flicker effects with customisable speed and intensity.
  - Sparkles with adjustable density and size.
  - Multiple uniform variables exposed in the Unity inspector.
- Scene `Extras` included for testing shader effects.
- For testing: `Task3Demo` in `Flames (Task 3)` folder.

## Resources 
- Clouds: https://www.pngwing.com/en/free-png-zwemm  
- Moon model: https://poly.pizza/m/9OPocAqXM0u  
- Saturn texture: https://www.solarsystemscope.com/textures/  
- Asteroid texture: https://www.texturecan.com/details/136/
- Background (stars, nebula): Drawn by [@Dominic418](https://github.com/Dominic418)
