# MyHikerPal

MyHikerPal is a comprehensive cross platform application designed for modern hikers who require a blend of safety, utility and performance tracking. Built with .NET MAUI, it provides a robust toolkit for navigating trails, monitoring health metrics and managing outdoor memories.

## Aim of the App
The primary aim of MyHikerPal is to enhance the safety and engagement of the hiking experience. By consolidating essential tools such as a smart camera, GPS tracking and an emergency SOS system into a single interface, it reduces the need for multiple devices and ensures that critical assistance is always within reach during outdoor excursions.

## Key Features

### Trail and Navigation
* **Live Hike Tracking:** Records real time statistics including distance (km), duration and steps taken using a baseline-offset sensor logic.
* **Route Visualisation:** Plots trail coordinates on an interactive map with zoom-to-start functionality.
* **Digital Compass:** Real time orientation tracking using the device magnetometer to ensure the correct heading.
* **History Logs:** Automatically synchronises completed hike data (elevation, duration and coordinates) to the cloud for progress review.

### Smart Photography
* **Computer Vision Analysis:** Real time blur detection and auto flash triggering based on environmental luminance.
* **Metadata Imprinting:** Automatically watermarks photos with GPS coordinates and timestamps using SkiaSharp rendering.
* **Interactive Gallery:** A 'Memories' tab with double tap zoom capabilities and native sharing integration.

### Safety and Utilities
* **Smart SOS System:** A fail safe emergency trigger that sends a precise GPS location to a customisable contact and broadcasts an SOS Morse code signal via the hardware flashlight.
* **Customisable SOS Contact:** Users can update emergency contact details directly within the application utilities.
* **Hydration Tracker:** A dynamic water intake component that synchronises daily glass counts to the dashboard.
* **Haptic Diagnostics:** Built in tools to test device vibration and sensor response.

## Technical Stack
* **Framework:** .NET MAUI (C#)
* **Graphics Engine:** SkiaSharp (for image processing and UI effects)
* **Backend:** Firebase (Authentication and Real time Database)
* **Hardware Integration:** Microsoft.Maui.Devices.Sensors

## Potential Future Features
* **Terrain Recognition:** Implementation of on-device AI to identify trail types and difficulty levels.
* **Offline Maps:** Capability to download map tiles for areas with zero cellular reception.
* **Social Trail Sharing:** Allowing users to publish custom routes for others in the community to follow.
* **Weather Alerts:** Integration with meteorological APIs to provide real-time mountain weather warnings.

---
*Developed by Muhammad Sirosh*
