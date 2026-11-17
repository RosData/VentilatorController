using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Text;
using VentilatorController.Business.Configurations;

namespace VentilatorController.Web.Helpers
{
    public static class CustomHtmlHelper
    {
        public static string ReplaceParameters(string html, ScheduleConfiguration cfg)
        {
            html = ReplacePlaceholder(html, "{RunFrom}", FormatTime(cfg.RunFrom));
            html = ReplacePlaceholder(html, "{RunTo}", FormatTime(cfg.RunTo));
            html = ReplacePlaceholder(html, "{RunningTime}", ((int)cfg.RunningTime.TotalMinutes).ToString());
            html = ReplacePlaceholder(html, "{WaitingTime}", ((int)cfg.WaitingTime.TotalMinutes).ToString());
            html = ReplacePlaceholder(html, "{AlwaysRunning}", FormatChecked(cfg.AlwaysRunning));
            html = ReplacePlaceholder(html, "{MainSwitchOnOff}", FormatChecked(cfg.MainSwitchOnOff));

            return html;

            /*
            string[] placeholders =
            {
                "{RunFrom}",
                "{RunTo}",
                "{RunningTime}",
                "{WaitingTime}",
                "{AlwaysRunning}",
                "{MainSwitchOnOff}"
            };

            string[] values =
            {
                FormatTime(cfg.RunFrom),
                FormatTime(cfg.RunTo),
                ((int)cfg.RunningTime.TotalMinutes).ToString(),
                ((int)cfg.WaitingTime.TotalMinutes).ToString(),
                FormatChecked(cfg.AlwaysRunning),
                FormatChecked(cfg.MainSwitchOnOff)
            };

            var sb = new StringBuilder();
            int idx = html.IndexOf(placeholders[0]);
            int idx2 = idx + placeholders[0].Length;        
           
            for (int i = 0; i < html.Length; i++)
            {                
                if (i == idx)
                {
                    sb.Append(values[0]);
                    i = idx2 - 1;
                }
                else
                {
                    sb.Append(html[i]);
                }
            }

            return sb.ToString();
            */
        }

        public static string ReplaceMessage(string page, string message, bool isError = false)
        {
            //class
            page = ReplacePlaceholder(page, "{msgClass}", isError ? "error" : "");
            //message
            page = ReplacePlaceholder(page, "{message}", message);

            return page;
        }

        public static string ReplacePlaceholder(string html, string placeholder, string value)
        {
            int idx = html.IndexOf(placeholder);
            if (idx < 0)
                return html;
           
            return string.Concat(
                html.Substring(0, idx), 
                value, 
                html.Substring(idx + placeholder.Length));
        }

        //*****
        public static Hashtable ParseFormUrlEncoded(Stream inputStream, int contentLength)
        {
            // Read exactly contentLength bytes (InputStream.Length may be 0 / not supported)
            byte[] buffer = new byte[contentLength];
            int offset = 0;

            while (offset < contentLength)
            {
                int read = inputStream.Read(buffer, offset, contentLength - offset);
                if (read <= 0) break;
                offset += read;
            }

            string raw = Encoding.UTF8.GetString(buffer, 0, offset);
            return ParseFormUrlEncodedString(raw);
        }

        public static ScheduleConfiguration ToScheduleConfig(Hashtable form)
        {
            var cfg = new ScheduleConfiguration();

            // Checkbox note:
            // if you add <input type="checkbox" name="AlwaysRunning" ...>
            // it will be present ONLY when checked (typically value "on")
            cfg.AlwaysRunning = form.Contains("AlwaysRunning");
            cfg.MainSwitchOnOff = form.Contains("MainSwitchOnOff");

            // Parse time "HH:mm"
            cfg.RunFrom = ParseTodayTime((string)form["RunFrom"]);
            cfg.RunTo = ParseTodayTime((string)form["RunTo"]);

            // Parse minutes
            int runningMin = ParseInt((string)form["RunningTime"], 1, 60);
            int waitingMin = ParseInt((string)form["WaitingTime"], 1, 60);

            cfg.RunningTime = TimeSpan.FromMinutes(runningMin);
            cfg.WaitingTime = TimeSpan.FromMinutes(waitingMin);

            return cfg;
        }

        public static Hashtable ParseFormUrlEncodedString(string rawParams)
        {
            Hashtable hash = new Hashtable();

            if (rawParams == null || rawParams.Length == 0)
                return hash;

            string[] pairs = rawParams.Split('&');
            foreach (var pair in pairs)
            {
                if (pair.Length == 0) continue;

                int eq = pair.IndexOf('=');
                string name;
                string value;

                if (eq >= 0)
                {
                    name = UrlDecode(pair.Substring(0, eq));
                    value = UrlDecode(pair.Substring(eq + 1));
                }
                else
                {
                    // key with no value
                    name = UrlDecode(pair);
                    value = "";
                }

                // If same key appears multiple times, last wins (ok for your form)
                hash[name] = value;

                Debug.WriteLine($"Form: {name} = {value}");
            }

            return hash;
        }

        /// <summary>
        /// Minimal URL decoder for x-www-form-urlencoded:
        /// - '+' -> ' '
        /// - %HH -> byte
        /// </summary>
        private static string UrlDecode(string s)
        {
            if (s == null) return "";

            // fast path
            bool needsDecode = false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '+' || c == '%') { needsDecode = true; break; }
            }
            if (!needsDecode) return s;

            byte[] bytes = new byte[s.Length]; // worst-case
            int b = 0;

            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '+')
                {
                    bytes[b++] = (byte)' ';
                }
                else if (c == '%' && i + 2 < s.Length)
                {
                    int hi = FromHex(s[i + 1]);
                    int lo = FromHex(s[i + 2]);
                    if (hi >= 0 && lo >= 0)
                    {
                        bytes[b++] = (byte)((hi << 4) | lo);
                        i += 2;
                    }
                    else
                    {
                        // invalid % sequence, keep as-is
                        bytes[b++] = (byte)c;
                    }
                }
                else
                {
                    // ASCII-safe; for non-ascii, the %HH path above is what matters
                    bytes[b++] = (byte)c;
                }
            }

            return Encoding.UTF8.GetString(bytes, 0, b);
        }

        static int FromHex(char c)
        {
            if (c >= '0' && c <= '9') return c - '0';
            if (c >= 'A' && c <= 'F') return c - 'A' + 10;
            if (c >= 'a' && c <= 'f') return c - 'a' + 10;
            return -1;
        }        

        public static string FormatTime(DateTime dt)
        {
            string timeString = dt.ToString("HH:mm");
            string[] timeParts = timeString.Split(':');

            return timeParts[0] + ":" + timeParts[1];
        }

        public static string FormatChecked(bool isChecked)
        {
            return isChecked ? "checked" : "";
        }

        private static DateTime ParseTodayTime(string hhmm)
        {
            // Expect "HH:mm"
            if (hhmm == null) throw new ArgumentException("Missing time value");

            int colon = hhmm.IndexOf(':');
            if (colon <= 0) throw new ArgumentException("Invalid time format");

            int hh = int.Parse(hhmm.Substring(0, colon));
            int mm = int.Parse(hhmm.Substring(colon + 1));

            // nanoFramework DateTime: safe to anchor to today's date
            DateTime now = DateTime.UtcNow; //new DateTime(2025, 12, 10)
            return new DateTime(now.Year, now.Month, now.Day, hh, mm, 0);
        }

        private static int ParseInt(string s, int min, int max)
        {
            int v = int.Parse(s);
            if (v < min) v = min;
            if (v > max) v = max;
            return v;
        }
    }
}
