# SonySRGA40
Crestron control module for a Sony SRGA40 PTZ Camera

To use the Crestron module, download these file and move them to your project's directory (the folder your working .smw file is in):
- SonySRGA40.umc
- SonySRGA40HttpS+.usp
- SonySRGA40HttpS+.ush
- SonySRGA40HttpInterface.clz
<br>This module will only work with a camera that has its SSL setting 'enabled.' Testing was performed with a self-signed certificate.

### Controls / Parameters:
<br> The controls and parameters listed here refer to the inputs and outputs of SonySRGA40.umc, the SIMPL Windows module.
The ".btn" suffix on a control name refers to a theoretical "button press," while ".fb" refers to feedback.

#### Parameters (user input)
- ip_address
  - The camera's IP address.
- username
  - The camera's username.
- password
  - The camera's password.
- poll_time
  - The module will poll the camera's status once every {poll_time} seconds (input unit is restricted to seconds).

#### Polling
- enable_polling
  - Drive signal high to enable polling the camera (this signal just enables an oscillator symbol).

#### Power
- power_on
  - On rising edge, sends command to turn camera on.
- power_standby
  - On rising edge, sends command to put camera into 'Standby' mode.
- power_reboot
  - On rising edge, sends command to power cycle camera.

#### PTZ
- pan_left
  - On rising edge (button press), sends command to pan camera left ('left' being from the camera's perspective, when camera is sitting on a table - if camera is mounted 'upside-down,' camera might pan right)
  - On falling edge (button release), sends command to stop camera movement
- pan_right
  - On rising edge, sends command to pan camera right.
  - On falling edge, sends command to stop camera movement
- tilt_up
  - On rising edge, sends command to tilt camera up.
  - On falling edge, sends command to stop camera movement
- tilt_down
  - On rising edge, sends command to tilt camera down.
  - On falling edge, sends command to stop camera movement
- up_left
  - On rising edge, sends command to tilt camera up and pan camera left.
  - On falling edge, sends command to stop camera movement
- up_right
  - On rising edge, sends command to tilt camera up and pan camera right.
  - On falling edge, sends command to stop camera movement
- down_left
  - On rising edge, sends command to tilt camera down and pan camera left.
  - On falling edge, sends command to stop camera movement
- down_right
  - On rising edge, sends command to tilt camera down and pan camera right.
  - On falling edge, sends command to stop camera movement
- zoom_in
  - On rising edge, sends command to zoom camera in.
  - On falling edge, sends command to stop camera movement
- zoom_out
  - On rising edge, sends command to zoom camera out.
  - On falling edge, sends command to stop camera movement

#### PresetCoords:
- preset_recall [1-5]
  - On rising edge, sends command to recall camera to corresponding preset PTZ values (see preset_store).
- preset_store [1-5]
  - On rising edge, sends command to store camera's current PTZ values to corresponding preset (the camera itself stores the PTZ values - you can see the positions in the web ui).
- home
  - On rising edge, returns the camera to the home location stored on the camera (use camera's web interface to set home position - camera didn't support changing home location, as of last test).
- privacy
  - On rising edge, returns the camera to [2200,0000]. The camera had trouble leaving a true 180 degree facing, so this is slightly offset.

#### AutoframingMultitracking:
- autoframe_on
  - On rising edge, sends command to turn on camera's auto-tracking feature.
- autoframe_off
  - On rising edge, sends command to turn off camera's auto-tracking feature (this will also turn off multi-tracking, but camera will retain the most recent multitracking settings for the next time auto-tracking is enabled).
- multitracking_on
  - On rising edge, sends command to turn on the camera's feature that directs the camera to track multiple targets
  - The camera will remember the last-selected number of targets to track in Multitracking mode
  - If Multitracking is off, the Autoframing feature will track 1 target
- multitracking_off
  - On rising edge, sends command to turn off the camera's feature that directs the camera to track multiple targets
- Multitrack [2-8]
  - On rising edge, sends command to change the number of targets that the camera will track, when Multitracking is enabled.
