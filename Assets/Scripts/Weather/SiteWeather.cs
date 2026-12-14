using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class SiteWeather : MonoBehaviour
{
    [Serializable] class Forecast { public Reading current; }
    [Serializable] class Reading
    {
        public float temperature_2m;
        public int relative_humidity_2m, weather_code, is_day;
        public string time;
    }
    public string Summary { get; private set; } = "Updating weather...";
    public string Source { get; private set; } = "Open-Meteo";
    public bool Loading { get; private set; }
    public int Code { get; private set; } = -1;
    public bool Daylight { get; private set; }
    public event Action Changed;
    TwinSettings site;
    UnityWebRequest active;
    float next;

    public void Begin(TwinSettings settings)
    {
        site = settings;
        Refresh();
    }

    void Update()
    {
        if (site && !Loading && Time.realtimeSinceStartup >= next) Refresh();
    }

    public void Refresh()
    {
        if (!Loading) StartCoroutine(Request());
    }

    IEnumerator Request()
    {
        Loading = true;
        Changed?.Invoke();
        string coords = FormattableString.Invariant($"latitude={site.latitude:F5}&longitude={site.longitude:F5}");
        string url = "https://api.open-meteo.com/v1/forecast?" + coords +
                "&current=temperature_2m,relative_humidity_2m,weather_code,is_day&timezone=auto";
        using (active = UnityWebRequest.Get(url))
        {
            active.timeout = 12;
            yield return active.SendWebRequest();
            Reading data = null;
            if (active.result == UnityWebRequest.Result.Success)
            {
                try { data = JsonUtility.FromJson<Forecast>(active.downloadHandler.text)?.current; }
                catch (ArgumentException) { }
            }
            bool valid = data?.time != null && data.time.Length >= 16;
            Code = valid ? data.weather_code : -1;
            Daylight = valid && data.is_day == 1;
            Summary = valid ? $"{data.temperature_2m:0.#}°C    {data.relative_humidity_2m}% RH    {Condition(data.weather_code)}"
                            : "Weather unavailable";
            Source = valid ? "Open-Meteo   /   " + data.time.Substring(11,5) + " local" : "Open-Meteo   /   Tap to retry";
            next = Time.realtimeSinceStartup + (valid ? 600 : 60);
        }
        active = null;
        Loading = false;
        Changed?.Invoke();
    }

    void OnDestroy() { active?.Dispose(); }

    static string Condition(int c) => c switch {
        0 => "Clear", 1 => "Mostly clear", 2 => "Partly cloudy", 3 => "Overcast",
        45 or 48 => "Fog", >= 51 and <= 57 => "Drizzle", >= 61 and <= 67 => "Rain",
        >= 71 and <= 77 or 85 or 86 => "Snow", >= 80 and <= 82 => "Showers",
        >= 95 and <= 99 => "Thunderstorm", _ => "Unknown"
    };
}
