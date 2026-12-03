#if !RW_1_7
// RimWorld 1.6 runs on Unity's Mono, which doesn't ship System.Text.Json. The net472 build carries this stand-in for the part
// of its API the harness and mod DevTests use, so their code compiles unchanged for both game versions. It writes the same
// shape System.Text.Json does with the same options: public properties, plus public fields with IncludeFields, member names as
// declared unless a naming policy is set, enums as numbers, [JsonIgnore] members left out. Reading fills public fields
// (IncludeFields) and properties with a public setter, ignores unknown keys unless UnmappedMemberHandling is Disallow, and
// returns an object-typed value as string, long, double, bool, List<object> or Dictionary<string, object>; read it as text,
// as the harness does with a JsonElement. Parameterized constructors, converters and other options are not supported.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;

namespace System.Text.Json.Serialization
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class JsonIgnoreAttribute : Attribute { }

    public enum JsonUnmappedMemberHandling { Skip, Disallow }
}

namespace System.Text.Json
{
    public class JsonException : Exception
    {
        public JsonException(string message, Exception inner = null) : base(message, inner) { }
    }

    public abstract class JsonNamingPolicy
    {
        public static JsonNamingPolicy CamelCase { get; } = new CamelCasePolicy();
        public abstract string ConvertName(string name);

        private sealed class CamelCasePolicy : JsonNamingPolicy
        {
            public override string ConvertName(string name) =>
                string.IsNullOrEmpty(name) || !char.IsUpper(name[0]) ? name : char.ToLowerInvariant(name[0]) + name.Substring(1);
        }
    }

    public sealed class JsonSerializerOptions
    {
        public bool IncludeFields { get; set; }
        public bool WriteIndented { get; set; }
        public bool PropertyNameCaseInsensitive { get; set; }
        public JsonNamingPolicy PropertyNamingPolicy { get; set; }
        public JsonUnmappedMemberHandling UnmappedMemberHandling { get; set; }
    }

    public static class JsonSerializer
    {
        private static readonly JsonSerializerOptions Defaults = new();

        public static string Serialize<TValue>(TValue value, JsonSerializerOptions options = null)
        {
            var text = new StringBuilder();
            new Writer(text, options ?? Defaults).Value(value, 0);
            return text.ToString();
        }

        public static TValue Deserialize<TValue>(string json, JsonSerializerOptions options = null)
        {
            try { return (TValue)Convert(new Reader(json).Document(), typeof(TValue), options ?? Defaults, "$"); }
            catch (Exception ex) when (ex is FormatException or OverflowException or IndexOutOfRangeException or ArgumentOutOfRangeException
                                           or InvalidCastException or KeyNotFoundException)
            { throw new JsonException(ex.Message, ex); }
        }

        // Members in declaration order: properties, then fields, as System.Text.Json lists them.
        private static IEnumerable<MemberInfo> Members(Type type, JsonSerializerOptions options)
        {
            var flags = BindingFlags.Public | BindingFlags.Instance;
            IEnumerable<MemberInfo> members = type.GetProperties(flags).Where(p => p.GetIndexParameters().Length == 0 && p.GetGetMethod() != null);
            if (options.IncludeFields) members = members.Concat(type.GetFields(flags));
            return members.Where(m => !m.IsDefined(typeof(JsonIgnoreAttribute), true));
        }

        private static string Name(MemberInfo member, JsonSerializerOptions options) =>
            options.PropertyNamingPolicy?.ConvertName(member.Name) ?? member.Name;

        private sealed class Writer
        {
            private readonly StringBuilder text;
            private readonly JsonSerializerOptions options;

            public Writer(StringBuilder text, JsonSerializerOptions options)
            {
                this.text = text; this.options = options;
            }

            private void NewLine(int depth)
            {
                if (options.WriteIndented) text.Append('\n').Append(' ', depth * 2);
            }

            public void Value(object value, int depth)
            {
                switch (value)
                {
                    case null: text.Append("null"); return;
                    case string s: String(s); return;
                    case char c: String(c.ToString()); return;
                    case bool b: text.Append(b ? "true" : "false"); return;
                    case Enum e: text.Append(System.Convert.ToInt64(e, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture)); return;
                    case float f: Number(f, f.ToString("R", CultureInfo.InvariantCulture)); return;
                    case double d: Number(d, d.ToString("R", CultureInfo.InvariantCulture)); return;
                    case decimal m: text.Append(m.ToString(CultureInfo.InvariantCulture)); return;
                    case DateTime dt: String(dt.ToString("o", CultureInfo.InvariantCulture)); return;
                    case DateTimeOffset dto: String(dto.ToString("o", CultureInfo.InvariantCulture)); return;
                    case Guid g: String(g.ToString()); return;
                    case IFormattable n when value.GetType().IsPrimitive: text.Append(n.ToString(null, CultureInfo.InvariantCulture)); return;
                    case IDictionary map:
                        Object(map.Keys.Cast<object>().Select(k => (System.Convert.ToString(k, CultureInfo.InvariantCulture), map[k])), depth);
                        return;
                    case IEnumerable list: Array(list, depth); return;
                }
                Object(Members(value.GetType(), options).Select(m => (Name(m, options),
                    m is PropertyInfo p ? p.GetValue(value) : ((FieldInfo)m).GetValue(value))), depth);
            }

            private void Number(double value, string formatted)
            {
                if (double.IsNaN(value) || double.IsInfinity(value))
                    throw new JsonException("NaN and infinite numbers are not valid JSON values");
                text.Append(formatted);
            }

            private void Object(IEnumerable<(string name, object value)> members, int depth)
            {
                text.Append('{');
                bool first = true;
                foreach (var (name, member) in members)
                {
                    if (!first) text.Append(',');
                    first = false;
                    NewLine(depth + 1);
                    String(name);
                    text.Append(options.WriteIndented ? ": " : ":");
                    Value(member, depth + 1);
                }
                if (!first) NewLine(depth);
                text.Append('}');
            }

            private void Array(IEnumerable list, int depth)
            {
                text.Append('[');
                bool first = true;
                foreach (var item in list)
                {
                    if (!first) text.Append(',');
                    first = false;
                    NewLine(depth + 1);
                    Value(item, depth + 1);
                }
                if (!first) NewLine(depth);
                text.Append(']');
            }

            private void String(string s)
            {
                text.Append('"');
                foreach (char c in s)
                {
                    switch (c)
                    {
                        case '"': text.Append("\\\""); break;
                        case '\\': text.Append("\\\\"); break;
                        case '\n': text.Append("\\n"); break;
                        case '\r': text.Append("\\r"); break;
                        case '\t': text.Append("\\t"); break;
                        default:
                            if (c < 0x20) text.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                            else text.Append(c);
                            break;
                    }
                }
                text.Append('"');
            }
        }

        private sealed class Reader
        {
            private readonly string json;
            private int at;

            public Reader(string json) => this.json = json;

            public object Document()
            {
                object value = Value();
                Space();
                if (at != json.Length) throw new FormatException($"unexpected text at offset {at}");
                return value;
            }

            private void Space()
            {
                while (at < json.Length && char.IsWhiteSpace(json[at])) at++;
            }

            private char Next()
            {
                Space();
                if (at >= json.Length) throw new FormatException("unexpected end of JSON");
                return json[at];
            }

            private object Value()
            {
                char c = Next();
                if (c == '{') return Object();
                if (c == '[') return Array();
                if (c == '"') return String();
                if (Literal("true")) return true;
                if (Literal("false")) return false;
                if (Literal("null")) return null;
                return Number();
            }

            private bool Literal(string word)
            {
                if (string.CompareOrdinal(json, at, word, 0, word.Length) != 0) return false;
                at += word.Length;
                return true;
            }

            private void Expect(char c)
            {
                if (Next() != c) throw new FormatException($"expected '{c}' at offset {at}");
                at++;
            }

            private Dictionary<string, object> Object()
            {
                var map = new Dictionary<string, object>();
                Expect('{');
                if (Next() == '}') { at++; return map; }
                while (true)
                {
                    Next();
                    string key = String();
                    Expect(':');
                    map[key] = Value();
                    if (Next() == ',') { at++; continue; }
                    Expect('}');
                    return map;
                }
            }

            private List<object> Array()
            {
                var list = new List<object>();
                Expect('[');
                if (Next() == ']') { at++; return list; }
                while (true)
                {
                    list.Add(Value());
                    if (Next() == ',') { at++; continue; }
                    Expect(']');
                    return list;
                }
            }

            private string String()
            {
                Expect('"');
                var text = new StringBuilder();
                while (true)
                {
                    char c = json[at++];
                    if (c == '"') return text.ToString();
                    if (c != '\\') { text.Append(c); continue; }
                    char e = json[at++];
                    switch (e)
                    {
                        case 'n': text.Append('\n'); break;
                        case 'r': text.Append('\r'); break;
                        case 't': text.Append('\t'); break;
                        case 'b': text.Append('\b'); break;
                        case 'f': text.Append('\f'); break;
                        case 'u':
                            text.Append((char)int.Parse(json.Substring(at, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                            at += 4;
                            break;
                        default: text.Append(e); break;
                    }
                }
            }

            private object Number()
            {
                int start = at;
                while (at < json.Length && "+-0123456789.eE".IndexOf(json[at]) >= 0) at++;
                if (at == start) throw new FormatException($"unexpected character '{json[at]}' at offset {at}");
                string token = json.Substring(start, at - start);
                if (long.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out long whole)) return whole;
                return double.Parse(token, NumberStyles.Float, CultureInfo.InvariantCulture);
            }
        }

        private static object Convert(object node, Type type, JsonSerializerOptions options, string where)
        {
            if (type == typeof(object)) return node;
            var underlying = Nullable.GetUnderlyingType(type);
            if (node == null) return type.IsValueType && underlying == null ? Activator.CreateInstance(type) : null;
            type = underlying ?? type;
            if (type == typeof(string))
                return node as string ?? throw new JsonException($"{where}: expected a string");
            if (type.IsEnum) return Enum.ToObject(type, System.Convert.ToInt64(node, CultureInfo.InvariantCulture));
            if (type.IsPrimitive || type == typeof(decimal))
            {
                if (node is string or List<object> or Dictionary<string, object>) throw new JsonException($"{where}: expected a {type.Name}");
                return System.Convert.ChangeType(node, type, CultureInfo.InvariantCulture);
            }
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Dictionary<,>))
            {
                var args = type.GetGenericArguments();
                var map = (IDictionary)Activator.CreateInstance(type);
                foreach (var pair in AsObject(node, where))
                    map[Convert(pair.Key, args[0], options, where)] = Convert(pair.Value, args[1], options, where + "." + pair.Key);
                return map;
            }
            if (type.IsArray || type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            {
                var item = type.IsArray ? type.GetElementType() : type.GetGenericArguments()[0];
                if (node is not List<object> items) throw new JsonException($"{where}: expected an array");
                var values = items.Select((element, i) => Convert(element, item, options, $"{where}[{i}]")).ToList();
                if (!type.IsArray)
                {
                    var list = (IList)Activator.CreateInstance(type);
                    foreach (var value in values) list.Add(value);
                    return list;
                }
                var array = System.Array.CreateInstance(item, values.Count);
                for (int i = 0; i < values.Count; i++) array.SetValue(values[i], i);
                return array;
            }
            object target = Activator.CreateInstance(type, true);
            var comparison = options.PropertyNameCaseInsensitive ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            var writable = Members(type, options).Where(m => m is FieldInfo f ? !f.IsInitOnly : ((PropertyInfo)m).GetSetMethod() != null).ToList();
            foreach (var pair in AsObject(node, where))
            {
                var member = writable.FirstOrDefault(m => string.Equals(Name(m, options), pair.Key, comparison));
                if (member == null)
                {
                    if (options.UnmappedMemberHandling == JsonUnmappedMemberHandling.Disallow)
                        throw new JsonException($"{where}: '{pair.Key}' does not map to a member of {type.Name}");
                    continue;
                }
                if (member is PropertyInfo property) property.SetValue(target, Convert(pair.Value, property.PropertyType, options, where + "." + pair.Key));
                else ((FieldInfo)member).SetValue(target, Convert(pair.Value, ((FieldInfo)member).FieldType, options, where + "." + pair.Key));
            }
            return target;
        }

        private static Dictionary<string, object> AsObject(object node, string where) =>
            node as Dictionary<string, object> ?? throw new JsonException($"{where}: expected an object");
    }
}
#endif
