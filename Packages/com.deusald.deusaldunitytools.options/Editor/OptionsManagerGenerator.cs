// MIT License

// DeusaldUnityTools:
// Copyright (c) 2020 Adam "Deusald" Orliński

// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:

// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.

// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace DeusaldUnityTools
{
    // Writes the typed options manager base class and interface from every option asset in the project
    public static class OptionsManagerGenerator
    {
        private static readonly Regex _IdentifierRegex = new("^[A-Za-z_][A-Za-z0-9_]*$");

        private const string _GENERATOR_MENU = "Tools/Options/Generate Options Manager";

        [MenuItem(_GENERATOR_MENU)]
        public static void Generate()
        {
            OptionsGeneratorSettings settings = OptionsGeneratorSettings.instance;
            List<OptionData>         options  = FindOptions();
            if (!Validate(settings, options)) return;

            List<Option> typedOptions = options.Where(o => o.StoredType != typeof(void))
                                               .Select(o => new Option(o))
                                               .OrderBy(o => o.Id, StringComparer.Ordinal)
                                               .ToList();

            Directory.CreateDirectory(settings.OutputFolder);
            WriteScript(settings, settings.InterfaceName, GenerateInterface(settings, typedOptions));
            WriteScript(settings, settings.ClassName,     GenerateClass(settings, typedOptions));
            AssetDatabase.Refresh();
            Debug.Log($"Generated {settings.ClassName} and {settings.InterfaceName} for {typedOptions.Count} options in {settings.OutputFolder}");
        }

        private static string GenerateInterface(OptionsGeneratorSettings settings, List<Option> options)
        {
            StringBuilder code = new();
            code.AppendLine($"public interface {settings.InterfaceName} : IOptionsManagerBase");
            code.AppendLine("{");

            foreach (Option option in options)
            {
                code.AppendLine($"    public {option.TypeName} {option.Id} {{ get; }}");
                code.AppendLine($"    public void Set{option.Id}({option.TypeName} newValue);");
                code.AppendLine($"    public event Action<{option.TypeName}>? {option.Id}Changed;");
                code.AppendLine();
            }

            TrimLastEmptyLine(code);
            code.AppendLine("}");
            return WrapInFile(settings, code.ToString());
        }

        private static string GenerateClass(OptionsGeneratorSettings settings, List<Option> options)
        {
            StringBuilder code = new();
            code.AppendLine($"public abstract class {settings.ClassName} : OptionsManagerBase, {settings.InterfaceName}");
            code.AppendLine("{");

            foreach (Option option in options)
            {
                string modifiers = option.Data.PropertyIsVirtual ? "virtual " : "";
                string setter    = option.Data.PropertyIsVirtual ? "protected set;" : "private set;";
                string toStored  = option.IsEnum ? "(int)newValue" : "newValue";
                code.AppendLine($"    public {modifiers}{option.TypeName} {option.Id} {{ get; {setter} }}");
                code.AppendLine($"    public void Set{option.Id}({option.TypeName} newValue) => Update{option.Kind}OptionDataValue(\"{option.Id}\", {toStored});");
                code.AppendLine($"    public event Action<{option.TypeName}>? {option.Id}Changed;");
                code.AppendLine();
            }

            AppendUpdateAndGet(code, options, "Int",    "int");
            AppendUpdateAndGet(code, options, "Bool",   "bool");
            AppendUpdateAndGet(code, options, "String", "string");
            AppendCustomIntMethods(code, options.Where(o => o.Data is IntOptionData { IntValuesType: IntValuesType.Custom }).ToList());

            TrimLastEmptyLine(code);
            code.AppendLine("}");
            return WrapInFile(settings, code.ToString());
        }

        private static void AppendUpdateAndGet(StringBuilder code, List<Option> options, string kind, string storedType)
        {
            List<Option> kindOptions = options.Where(o => o.Kind == kind).ToList();

            code.AppendLine($"    public override void Update{kind}OptionDataValue(string optionId, {storedType} newValue)");

            // Without options of this kind a switch would only return, leaving RaiseOptionChanged unreachable
            if (kindOptions.Count == 0)
            {
                code.AppendLine("    { }");
                code.AppendLine();
            }
            else
            {
                AppendUpdateBody(code, kindOptions);
            }

            code.AppendLine($"    public override {storedType} Get{kind}OptionDataValue(string optionId)");
            code.AppendLine("    {");
            code.AppendLine("        return optionId switch");
            code.AppendLine("        {");
            foreach (Option option in kindOptions)
            {
                code.AppendLine($"            \"{option.Id}\" => {(option.IsEnum ? "(int)" : "")}{option.Id},");
            }

            code.AppendLine($"            _ => {(storedType == "string" ? "\"\"" : "default")}");
            code.AppendLine("        };");
            code.AppendLine("    }");
            code.AppendLine();
        }

        private static void AppendUpdateBody(StringBuilder code, List<Option> kindOptions)
        {
            code.AppendLine("    {");
            code.AppendLine("        switch (optionId)");
            code.AppendLine("        {");
            foreach (Option option in kindOptions)
            {
                string value = option.IsEnum ? $"({option.TypeName})newValue" : "newValue";
                code.AppendLine($"            case \"{option.Id}\":");
                code.AppendLine($"                {option.Id} = {value};");
                code.AppendLine($"                {option.Id}Changed?.Invoke({value});");
                code.AppendLine("                break;");
            }

            code.AppendLine("            default:");
            code.AppendLine("                return;");
            code.AppendLine("        }");
            code.AppendLine();
            code.AppendLine("        RaiseOptionChanged(optionId);");
            code.AppendLine("    }");
            code.AppendLine();
        }

        // Custom int options get abstract Get<Id>Text, Get<Id>MaxValue and Get<Id>DefaultValue methods the manager implements
        private static void AppendCustomIntMethods(StringBuilder code, List<Option> customOptions)
        {
            (string Suffix, string ReturnType, string Access, string Parameter, string Fallback)[] methods =
            {
                ("Text",         "string", "public",    ", int value", "\"\""),
                ("MaxValue",     "int",    "public",    "",            "0"),
                ("DefaultValue", "int",    "protected", "",            "0")
            };

            foreach ((string suffix, string returnType, string access, string parameter, string fallback) in methods)
            {
                code.AppendLine($"    {access} override {returnType} GetCustomIntOption{suffix}(string optionId{parameter})");
                code.AppendLine("    {");
                code.AppendLine("        return optionId switch");
                code.AppendLine("        {");
                foreach (Option option in customOptions)
                {
                    string argument = parameter.Length == 0 ? "" : option.IsEnum ? $"({option.TypeName})value" : "value";
                    code.AppendLine($"            \"{option.Id}\" => Get{option.Id}{suffix}({argument}),");
                }

                code.AppendLine($"            _ => {fallback}");
                code.AppendLine("        };");
                code.AppendLine("    }");
                code.AppendLine();

                foreach (Option option in customOptions)
                {
                    string abstractParameter = parameter.Length == 0 ? "" : $"{option.TypeName} value";
                    code.AppendLine($"    protected abstract {returnType} Get{option.Id}{suffix}({abstractParameter});");
                }

                if (customOptions.Count > 0) code.AppendLine();
            }
        }

        private static string WrapInFile(OptionsGeneratorSettings settings, string body)
        {
            StringBuilder file = new();
            file.AppendLine("// @formatter:off");
            file.AppendLine($"// Generated by {_GENERATOR_MENU} from the option assets. Don't edit it: the next generation replaces it.");
            file.AppendLine();
            file.AppendLine("#nullable enable");
            file.AppendLine();
            file.AppendLine("using System;");
            file.AppendLine("using DeusaldUnityTools;");
            file.AppendLine();

            if (string.IsNullOrEmpty(settings.Namespace))
            {
                file.Append(body);
                return file.ToString();
            }

            file.AppendLine($"namespace {settings.Namespace}");
            file.AppendLine("{");
            foreach (string line in body.TrimEnd('\n', '\r').Split('\n'))
            {
                string trimmed = line.TrimEnd('\r');
                file.AppendLine(trimmed.Length == 0 ? "" : "    " + trimmed);
            }

            file.AppendLine("}");
            return file.ToString();
        }

        private static void WriteScript(OptionsGeneratorSettings settings, string typeName, string content)
        {
            string path = Path.Combine(settings.OutputFolder, typeName + ".cs").Replace('\\', '/');
            File.WriteAllText(path, content.Replace("\r\n", "\n").Replace("\n", "\r\n"), new UTF8Encoding(true));
        }

        private static bool Validate(OptionsGeneratorSettings settings, List<OptionData> options)
        {
            bool valid = true;

            foreach ((string name, string value) in new[] { ("Class name", settings.ClassName), ("Interface name", settings.InterfaceName) })
            {
                if (_IdentifierRegex.IsMatch(value)) continue;
                Debug.LogError($"Options generator: {name} \"{value}\" isn't a valid C# identifier (Project Settings > Options Generator)");
                valid = false;
            }

            if (!settings.OutputFolder.StartsWith("Assets/") && settings.OutputFolder != "Assets")
            {
                Debug.LogError($"Options generator: output folder \"{settings.OutputFolder}\" has to be inside Assets");
                valid = false;
            }

            Dictionary<string, OptionData> ids = new();
            foreach (OptionData option in options)
            {
                if (!_IdentifierRegex.IsMatch(option.OptionId))
                {
                    Debug.LogError($"Options generator: option id \"{option.OptionId}\" of {option.name} isn't a valid C# identifier", option);
                    valid = false;
                    continue;
                }

                if (ids.TryGetValue(option.OptionId, out OptionData other))
                {
                    Debug.LogError($"Options generator: {option.name} and {other.name} share the option id {option.OptionId}", option);
                    valid = false;
                    continue;
                }

                ids.Add(option.OptionId, option);

                if (option is IntOptionData { CastValueToEnum: true } intOption && OptionEnumTypes.Find(intOption.EnumTypeName) == null)
                {
                    Debug.LogError($"Options generator: {option.name} casts to the enum \"{intOption.EnumTypeName}\", which wasn't found", option);
                    valid = false;
                }
            }

            return valid;
        }

        private static List<OptionData> FindOptions()
        {
            return AssetDatabase.FindAssets($"t:{nameof(OptionData)}")
                                .Select(AssetDatabase.GUIDToAssetPath)
                                .Select(AssetDatabase.LoadAssetAtPath<OptionData>)
                                .Where(o => o != null)
                                .ToList();
        }

        private static void TrimLastEmptyLine(StringBuilder code)
        {
            string newLine = Environment.NewLine;
            if (code.Length >= newLine.Length * 2 && code.ToString(code.Length - newLine.Length * 2, newLine.Length * 2) == newLine + newLine)
            {
                code.Length -= newLine.Length;
            }
        }

        private readonly struct Option
        {
            public OptionData Data     { get; }
            public string     Id       => Data.OptionId;
            public bool       IsEnum   { get; }
            public string     Kind     { get; }
            public string     TypeName { get; }

            public Option(OptionData data)
            {
                Type? enumType = data is IntOptionData { CastValueToEnum: true } intOption ? OptionEnumTypes.Find(intOption.EnumTypeName) : null;
                Data   = data;
                IsEnum = enumType != null;
                Kind = data switch
                {
                    BoolOptionData => "Bool",
                    IntOptionData  => "Int",
                    _              => "String"
                };
                TypeName = enumType != null ? "global::" + enumType.FullName!.Replace('+', '.') : Kind.ToLowerInvariant();
            }
        }
    }
}