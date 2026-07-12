/* 
 * See ReadMe.txt for details on how to connect SIMPL Windows to the Simple+ Module.
 * Any changes made to this file may require changes to the SonySRGA40.usp file (and compile to .ush file).
 * add #User_SimplSharp_Library "SonySRGA40HttpInterface" to your SIMPL+ code, right above the Inputs section
 * 
 * use NuGet to add Crestron.SimplSharp.SDK.Library to your SIMPL# project references
 * Compiled with .NET Framework 4.7.2 in Visual Studio Community 2022
 */

using Crestron.SimplSharp;
using Crestron.SimplSharp.Net;
using Crestron.SimplSharp.Net.Https;
using System;

namespace SonySRGA40HttpInterface
{
    public delegate void myDelegate(ushort Value);
    public class SRGA40
    {
        // Input
        public string ip { get; set; }
        public string user { get; set; }
        public string password { get; set; }

        // Output
        public ushort power_state { get; private set; }
        public ushort autoframe_state { get; private set; }
        public ushort multitracking_state { get; private set; }
        public ushort multitrack_num_state { get; private set; } // for # of targets
        public ushort framing_state { get; private set; }

        // Power
        private string power_on { get; set; }
        private string power_standby { get; set; }
        private string power_reboot { get; set; }
        private string power_query { get; set; }

        // Autoframing
        private string autoframe_query { get; set; }
        private string autoframe_on { get; set; }
        private string autoframe_off { get; set; }
        private string multitracking_on { get; set; }
        private string multitracking_off { get; set; }

        // Pan-Tilt-Zoom
        private string pantilt_stop { get; set; }
        private string zoom_stop { get; set; }
        private string pan_left { get; set; }
        private string pan_right { get; set; }
        private string tilt_up { get; set; }
        private string tilt_down { get; set; }
        private string up_left { get; set; }
        private string up_right { get; set; }
        private string down_right { get; set; }
        private string down_left { get; set; }
        private string zoom_in { get; set; }
        private string zoom_out { get; set; }

        // Position Presets
        private string preset_recall { get; set; }
        private string preset_clear { get; set; }
        private string preset_tn_clear { get; set; }
        private string preset_store { get; set; }
        private string home { get; set; }
        private string privacy { get; set; }

        // Delegate
        public myDelegate SRGA40Delegate { get; set; }

        // Power Functions
        public void powerOn()
        {
            power_on = $"https://{ip}/command/main.cgi?System=on";
            sendCommand(power_on);
            power_state = 1;

            CrestronConsole.PrintLine("powerOn");
        }

        public void powerStandby()
        {
            power_standby = $"https://{ip}/command/main.cgi?System=standby";
            sendCommand(power_standby);
            power_state = 0;

            CrestronConsole.PrintLine("powerStandby");
        }

        public void powerReboot()
        {
            power_reboot = $"https://{ip}/command/main.cgi?System=reboot";
            sendCommand(power_reboot);
            power_state = 1;

            CrestronConsole.PrintLine("powerReboot");
        }

        public void queryPower()
        {
            power_query = $"https://{ip}/command/inquiry.cgi?inq=sysinfo";
            sendCommand(power_query);

            CrestronConsole.PrintLine("queryPower");
        }

        // Autoframing Functions
        public void autoframeOn()
        {
            autoframe_on = $"https://{ip}/analytics/ptzautoframing.cgi?PtzAutoFraming=on";
            sendCommand(autoframe_on);
            autoframe_state = 1;

            CrestronConsole.PrintLine("autoframeOn");
        }

        public void autoframeOff()
        { 
            autoframe_off = $"https://{ip}/analytics/ptzautoframing.cgi?PtzAutoFraming=off";
            sendCommand(autoframe_off);
            autoframe_state = 0;

            CrestronConsole.PrintLine("autoframeOff");
        }

        public void multitrackingOn()
        {
            multitracking_on = $"https://{ip}/analytics/ptzautoframing.cgi?PtzAutoFramingMultiTrackingEnable=on";
            sendCommand(multitracking_on);
            multitracking_state = 1;

            CrestronConsole.PrintLine("multitrackingOn");
        }
        
        public void multitrackingOff()
        {
            multitracking_off = $"https://{ip}/analytics/ptzautoframing.cgi?PtzAutoFramingMultiTrackingEnable=off";
            sendCommand(multitracking_off);
            multitracking_state = 0;

            CrestronConsole.PrintLine("multitrackingOff");
        }

        public void multiTrack(ushort i)
        {
            string c = $"https://{ip}/analytics/ptzautoframing.cgi?PtzAutoFramingMultiTrackingTargetNum=" + i.ToString();
            sendCommand(c);
            multitrack_num_state = i;

            CrestronConsole.PrintLine("multiTrack");
        }

        public void framing(ushort i)
        {
            string c = $"https://{ip}/analytics/ptzautoframing.cgi?PtzAutoFramingPresetCall=" + i.ToString();
            sendCommand(c);
            framing_state = i;

            CrestronConsole.PrintLine("framing");
        }

        public void queryFraming()
        {
            autoframe_query = $"https://{ip}/command/inquiry.cgi?inq=ptzautoframing";
            sendCommand(autoframe_query);

            CrestronConsole.PrintLine("queryFraming");
        }

        // Pant-Tilt-Zoom Functions
        public void pantiltStop()
        {
            pantilt_stop = $"https://{ip}/command/ptzf.cgi?Move=stop,pantilt";
            sendCommand(pantilt_stop);

            CrestronConsole.PrintLine("pantiltStop");
        }

        public void panLeft()
        {
            pan_left = $"https://{ip}/command/ptzf.cgi?Move=left,6";
            sendCommand(pan_left);

            CrestronConsole.PrintLine("panLeft");
        }

        public void panRight()
        {
            pan_right = $"https://{ip}/command/ptzf.cgi?Move=right,6";
            sendCommand(pan_right);

            CrestronConsole.PrintLine("panRight");
        }

        public void tiltUp()
        {
            tilt_up = $"https://{ip}/command/ptzf.cgi?Move=up,6";
            sendCommand(tilt_up);

            CrestronConsole.PrintLine("tiltUp");
        }

        public void tiltDown()
        {
            tilt_down = $"https://{ip}/command/ptzf.cgi?Move=down,6";
            sendCommand(tilt_down);

            CrestronConsole.PrintLine("tiltDown");
        }

        public void upLeft()
        {
            up_left = $"https://{ip}/command/ptzf.cgi?Move=up-left,6";
            sendCommand(up_left);

            CrestronConsole.PrintLine("upLeft");
        }

        public void upRight()
        {
            up_right = $"https://{ip}/command/ptzf.cgi?Move=up-right,6";
            sendCommand(up_right);

            CrestronConsole.PrintLine("upRight");
        }

        public void downRight()
        {
            down_right = $"https://{ip}/command/ptzf.cgi?Move=down-right,6";
            sendCommand(down_right);

            CrestronConsole.PrintLine("downRight");
        }

        public void downLeft()
        {
            down_left = $"https://{ip}/command/ptzf.cgi?Move=down-left,6";
            sendCommand(down_left);

            CrestronConsole.PrintLine("downLeft");
        }

        public void zoomStop()
        {
            zoom_stop = $"https://{ip}/command/ptzf.cgi?Move=stop,zoom";
            sendCommand(zoom_stop);

            CrestronConsole.PrintLine("zoomStop");
        }

        public void zoomIn()
        {
            zoom_in = $"https://{ip}/command/ptzf.cgi?Move=tele,4";
            sendCommand(zoom_in);

            CrestronConsole.PrintLine("zoomIn");
        }

        public void zoomOut()
        {
            zoom_out = $"https://{ip}/command/ptzf.cgi?Move=wide,4";
            sendCommand(zoom_out);

            CrestronConsole.PrintLine("zoomOut");
        }

        public void presetRecall(int i)
        {
            preset_recall = $"https://{ip}/command/presetposition.cgi?PresetCall=" + i.ToString();
            sendCommand(preset_recall);

            CrestronConsole.PrintLine("presetRecall: " + i.ToString());
        }

        public void presetStore(int i)
        {
            preset_clear = $"https://{ip}/command/presetposition.cgi?PresetClear=" + i.ToString();
            preset_tn_clear = $"https://{ip}/command/presetposition.cgi?PresetThumbnailClear=" + i.ToString();
            preset_store = $"https://{ip}/command/presetposition.cgi?PresetSet=" + i.ToString();

            sendCommand(preset_clear);
            sendCommand(preset_tn_clear);
            sendCommand(preset_store);

            CrestronConsole.PrintLine("presetStore: " + i.ToString());
        }

        public void homeFunc()
        {
            home = $"https://{ip}/command/presetposition.cgi?HomePos=recall";
            sendCommand(home);

            CrestronConsole.PrintLine("homeFunc");
        }

        public void privacyFunc()
        {
            privacy = $"https://{ip}/command/ptzf.cgi?AbsolutePanTilt=2200,0000,18";
            sendCommand(privacy);

            CrestronConsole.PrintLine("privacyFunc");
        }

        // Internal Functions
        private void sendCommand(string c)
        {
            string r;

            if (c.Length > 0)
            {
                r = Connect(c);
            }
            else
            {
                CrestronConsole.PrintLine("Err-rar: sendCommand argument cmd is null");
                r = "";
            }

            parseQuery(r);
            SRGA40Delegate(1);       // arg doesn't matter - it could be any 16-bit unsigned int
        }

        private string Connect(string c)
        {
            string r;

            var client = new HttpsClient();
            client.AuthenticationMethod = AuthMethod.DIGEST;
            client.HostVerification = false;
            client.PeerVerification = false;
            client.Timeout = 5;
            client.TimeoutEnabled = true;
            client.UserName = user;
            client.Password = password;
            client.KeepAlive = false;
            client.Verbose = true;
            client.AllowAutoRedirect = true;
            client.IncludeHeaders = true;
            client.Url.Parse(c);

            try
            {
                r = client.Get(c);
                CrestronConsole.PrintLine("HTTPS content: " + r); // for debug
                return r;
            }
            catch (Exception e)
            {
                CrestronConsole.PrintLine("Exception: " + e.Message);
                return "";
            }
        }

        private void parseQuery(string s)
        {
            if (s != null)
            {
                if (s.Contains("Power=on&"))
                {
                    power_state = 1;
                }
                if (s.Contains("Power=standby&"))
                {
                    power_state = 0;
                }
                if (s.Contains("PtzAutoFraming=on&"))
                {
                    autoframe_state = 1;
                }
                if (s.Contains("PtzAutoFraming=off&"))
                {
                    autoframe_state = 0;
                }
                if (s.Contains("PtzAutoFramingMultiTrackingEnable=on&"))
                {
                    multitracking_state = 1;
                }
                if (s.Contains("PtzAutoFramingMultiTrackingEnable=off&"))
                {
                    multitracking_state = 0;
                }
                if (s.Contains("PtzAutoFramingPresetNum=3&"))
                {
                    framing_state = 3;
                }
                if (s.Contains("PtzAutoFramingPresetNum=2&"))
                {
                    framing_state = 2;
                }
                if (s.Contains("PtzAutoFramingPresetNum=1&"))
                {
                    framing_state = 1;
                }
                if (s.Contains("PtzAutoFramingMultiTrackingTargetNum=2&"))
                {
                    multitrack_num_state = 2;
                }
                if (s.Contains("PtzAutoFramingMultiTrackingTargetNum=3&"))
                {
                    multitrack_num_state = 3;
                }
                if (s.Contains("PtzAutoFramingMultiTrackingTargetNum=4&"))
                {
                    multitrack_num_state = 4;
                }
                if (s.Contains("PtzAutoFramingMultiTrackingTargetNum=5&"))
                {
                    multitrack_num_state = 5;
                }
                if (s.Contains("PtzAutoFramingMultiTrackingTargetNum=6&"))
                {
                    multitrack_num_state = 6;
                }
                if (s.Contains("PtzAutoFramingMultiTrackingTargetNum=7&"))
                {
                    multitrack_num_state = 7;
                }
                if (s.Contains("PtzAutoFramingMultiTrackingTargetNum=8&"))
                {
                    multitrack_num_state = 8;
                }
            }
            else
            {
                return; // no response string
            }
        }
    }
}