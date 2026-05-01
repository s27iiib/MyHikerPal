# MyHikerPal

MyHikerPal is a cross platform application to meet the needs of modern hikers who need a combination of safety, utility and performance tracking. Built with .NET MAUI, it offers a powerful set of navigating trail functions, health monitoring and capture of outdoor memories.

## Aim of the App
The fundamental purpose of MyHikerPal is to promote safety during hiking, It is able to group together the key features of a smart camera, GPS positioning and an emergency SOS into one interface, meaning that when on an outdoor trip, there are no more than several devices to carry and critical help will be available at all times.

## Key Features

### Trail and Navigation
* **Live Hike Tracking: Measures real time values such as distance (km), time and steps used with a baseline offset sensor logic.
* **Route Visualisation: Visualises trail coordinates on an interactive map, and enables zoom to start.
* **Digital Compass: Real time orientation tracking where the device magnetometer is used to make sure that the correct heading is taken.
* **history Logs: Automatically uploads hike data (elevation, duration and coordinates) of completed hikes to the cloud so that progress can be reviewed.

### Smart Photography
* **Computer Vision Analysis: Auto flash trigger and real time blur detection on the basis of environment luminance.
* **Metadata Imprinting: Photos are automatically watermarked with GPS position and time by SkiaSharp rendering.
* **Interactive Gallery: A tab with a Memories feature with the option of a double tap zoom and an in built share option.

### Safety and Utilities
* **Smart SOS System: A fail safe emergency trigger which forwards a finer GPS position to a personalised contact as well as transmits an SOS Morse code signal through the hardware flashlight and vibration.
* **Personalisable SOS Contact: The user is allowed to edit emergency contact information in the application utilities.
* **Hydration Tracker: An active water consumption device which will synchronise the number of glasses daily to the dashboard.
* **Haptic Diagnostics:** Built in tools to test device vibration and sensor response.

## Technical Stack
* **Framework:** .NET MAUI (C#)
* **Graphics Engine: SkiaSharp (to process images and effects in the UI)
* Backend Firebase (Authentication and Real time Database)
* **Hardware Integration:** Microsoft.Maui.Devices.Sensors

## Sensors Used
* **GPS**
* **Magnetometer**
* **Accelerometer**
* **Camera**
* **Flash**

## Potential Future Features
* **Terrain Recognition: On device AI to recognize the type of trail and its difficulty level.
* **Offline Maps: Ability to download map tiles of regions where there is no cellular coverage.
* **Social Trail Sharing: This will enable users to share their own routes with the community to follow.
* **Weather Alerts: The APIs are integrated with the meteorological APIs to give real time warnings of weather in the mountains.

---
Muhammad Sirosh, the inventor of it.

Dedicated to the my brilliant Teachers, Adrian Davison and Adam Miles, special thanks to  Mr.Adrian Davison for constructive feedback.
