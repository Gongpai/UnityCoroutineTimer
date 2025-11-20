using UnityEngine;

namespace KongZEE.Utilities
{
    public static class TimeUtilities
    {
        public static string ConvertTimeSecondToString(float time)
        {
            int sec = (int)(time % 60.0f);
            int min = (int)((time / 60.0f) % 60.0f);

            return $"{min.ToString("00")}:{sec.ToString("00")}";
        }

        public static string ConvertSecondToString(float time)
        {
            return $"{(Mathf.FloorToInt(time / 3600) % 24).ToString("00")}:{(Mathf.FloorToInt(time / 60) % 60).ToString("00")}:{(Mathf.FloorToInt(time) % 60).ToString("00")}";
        }
    }
}