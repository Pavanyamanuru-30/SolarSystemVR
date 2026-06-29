# Solar System & Mars VR Simulation

A dual-scale Unity 6 simulation featuring a mathematically accurate orbital model of the Solar System and a fully interactive, first-person Virtual Reality experience on the surface of Mars.

## 🚀 Features

*   **Keplerian Orbital Mechanics:** Planets orbit the Sun dynamically using complex mathematical models (`KeplerOrbit.cs`) calculating True Anomalies and Eccentric Anomalies in real-time, completely bypassing traditional Unity Physics for massive scalability.
*   **Universal Render Pipeline (URP):** Optimized rendering featuring high-quality Metallic and Emissive Sci-Fi materials for the Martian habitats, maintaining the strict 90fps+ requirement for VR comfort.
*   **Hybrid Input System:** Seamlessly toggle between standard PC Keyboard/Mouse controls and Meta Quest VR headsets at runtime using a custom `VRToggleManager`.
*   **Interactive Martian Habitat:** Explore the `Modular 6m 4` / `Airlock5x3x10` dome featuring proximity-based sliding airlock doors.
*   **Advanced Physics Bypassing:** Utilizes a custom Layer Collision Matrix to allow the player to seamlessly navigate complex architectural prefabs while still perfectly colliding with the high-resolution `HRSC CTX Terrain`.
*   **Seamless Cinematic Transitions:** Travel from deep space down to the Martian surface without loading screens via dynamic coroutines and asynchronous scene loading.

## 📂 Architecture Overview

The project is split into two distinct macro and micro environments to prevent floating-point precision jittering:

1.  **`SolarSystem.unity`**: The macro-scale space simulation.
2.  **`Terrain Demo Scene.unity`**: The micro-scale first-person Mars colony.

### Core Scripts
*   `KeplerOrbit.cs`: Core orbital math.
*   `AirlockLogic.cs`: Master controller for habitat triggers and door state management.
*   `AirlockDoor.cs`: Code-driven linear interpolation (Lerp) for smooth mechanical door animations.
*   `SeamlessTransition.cs`: Asynchronous scene loading and cinematic camera effects.

## 🛠️ Installation & Setup

1.  Clone this repository:
    ```bash
    git clone https://github.com/YourUsername/SolarSystem.git
    ```
2.  Open the project using **Unity 6000.0** (or newer).
3.  Ensure the **Universal RP** and **Meta XR** packages are installed via the Package Manager.
4.  Open `Assets/Scenes/Terrain Demo Scene.unity` and press Play.
5.  Press the **'V'** key to toggle between PC Mouse Look and the Meta XR Simulator.

## 📝 License
This project is created for educational and presentation purposes.
