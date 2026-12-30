using BepInEx.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

namespace SPTRecoilRework.Config
{
    // BepInEx 6 has no built-in Unity types. These write the same text BepInEx 5 did
    // ({"x":1.0,"y":2.0}), so values copied from an old .cfg still load.
    public static class UnityConfigConverters
    {
        private static readonly Regex Component = new Regex("\"(?<key>[xyz])\"\\s*:\\s*(?<value>[-+0-9.eE]+)");

        public static void Register()
        {
            Add<Vector2>(
                v => $"{{\"x\":{Format(v.x)},\"y\":{Format(v.y)}}}",
                p => new Vector2(p["x"], p["y"]));

            Add<Vector3>(
                v => $"{{\"x\":{Format(v.x)},\"y\":{Format(v.y)},\"z\":{Format(v.z)}}}",
                p => new Vector3(p["x"], p["y"], p["z"]));
        }

        private static void Add<T>(Func<T, string> write, Func<Dictionary<string, float>, T> read)
        {
            // another mod may have registered it already
            if (TomlTypeConverter.CanConvert(typeof(T))) return;

            TomlTypeConverter.AddConverter(typeof(T), new TypeConverter
            {
                ConvertToString = (value, type) => write((T)value),
                ConvertToObject = (text, type) => read(Parse(text))
            });
        }

        private static string Format(float value) => value.ToString("0.0#####", CultureInfo.InvariantCulture);

        private static Dictionary<string, float> Parse(string text)
        {
            var parts = new Dictionary<string, float>();
            foreach (Match match in Component.Matches(text))
            {
                parts[match.Groups["key"].Value] = float.Parse(match.Groups["value"].Value, CultureInfo.InvariantCulture);
            }

            return parts;
        }
    }
}
