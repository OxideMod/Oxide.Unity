extern alias References;
using System;
using System.Globalization;
using References::Newtonsoft.Json;
using UnityEngine;

namespace Oxide.Core.Unity
{
    /// <summary>
    /// Reads and writes the Unity math types as plain objects
    /// </summary>
    public class UnityMathConverter : JsonConverter
    {
        private static readonly string[] VectorNames = { "x", "y", "z", "w" };
        private static readonly string[] ColorNames = { "r", "g", "b", "a" };

        public static readonly Type[] Types = { typeof(Vector2), typeof(Vector3), typeof(Vector4), typeof(Quaternion), typeof(Color) };

        public override bool CanConvert(Type objectType) => Array.IndexOf(Types, objectType) >= 0;

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            writer.WriteStartObject();

            switch (value)
            {
                case Vector2 vector:
                    Write(writer, "x", vector.x);
                    Write(writer, "y", vector.y);
                    break;

                case Vector3 vector:
                    Write(writer, "x", vector.x);
                    Write(writer, "y", vector.y);
                    Write(writer, "z", vector.z);
                    break;

                case Vector4 vector:
                    Write(writer, "x", vector.x);
                    Write(writer, "y", vector.y);
                    Write(writer, "z", vector.z);
                    Write(writer, "w", vector.w);
                    break;

                case Quaternion quaternion:
                    Write(writer, "x", quaternion.x);
                    Write(writer, "y", quaternion.y);
                    Write(writer, "z", quaternion.z);
                    Write(writer, "w", quaternion.w);
                    break;

                case Color color:
                    Write(writer, "r", color.r);
                    Write(writer, "g", color.g);
                    Write(writer, "b", color.b);
                    Write(writer, "a", color.a);
                    break;
            }

            writer.WriteEndObject();
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            // The last component is the w of an identity quaternion or the alpha of an opaque color when it is missing
            float[] values = { 0f, 0f, 0f, objectType == typeof(Vector4) ? 0f : 1f };
            Read(reader, objectType == typeof(Color) ? ColorNames : VectorNames, values);

            if (objectType == typeof(Vector2))
            {
                return new Vector2(values[0], values[1]);
            }

            if (objectType == typeof(Vector3))
            {
                return new Vector3(values[0], values[1], values[2]);
            }

            if (objectType == typeof(Vector4))
            {
                return new Vector4(values[0], values[1], values[2], values[3]);
            }

            if (objectType == typeof(Quaternion))
            {
                return new Quaternion(values[0], values[1], values[2], values[3]);
            }

            return new Color(values[0], values[1], values[2], values[3]);
        }

        private static void Write(JsonWriter writer, string name, float value)
        {
            writer.WritePropertyName(name);
            writer.WriteValue(value);
        }

        // Accepts an object with the given member names or an array in the same order, anything else in it is skipped
        private static void Read(JsonReader reader, string[] names, float[] values)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return;
            }

            if (reader.TokenType != JsonToken.StartObject && reader.TokenType != JsonToken.StartArray)
            {
                throw new JsonSerializationException($"Unexpected token {reader.TokenType} at '{reader.Path}'");
            }

            bool isArray = reader.TokenType == JsonToken.StartArray;
            int index = 0;

            while (reader.Read() && reader.TokenType != JsonToken.EndObject && reader.TokenType != JsonToken.EndArray)
            {
                if (reader.TokenType == JsonToken.Comment)
                {
                    continue;
                }

                if (!isArray)
                {
                    index = Array.IndexOf(names, (string)reader.Value);
                    reader.Read();
                }

                if (reader.TokenType == JsonToken.StartObject || reader.TokenType == JsonToken.StartArray)
                {
                    reader.Skip();
                }
                else if (index >= 0 && index < values.Length && reader.Value != null)
                {
                    values[index] = Convert.ToSingle(reader.Value, CultureInfo.InvariantCulture);
                }

                index++;
            }
        }
    }
}
