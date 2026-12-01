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

using System.Collections.Generic;
using Unity.Localization;
using Unity.Localization.Editor;
using UnityEditor;

namespace DeusaldUnityTools
{
    // Offers the string entries of every built-in localization table collection as "<collection>/<key>".
    // Compiled only when the built-in Localization Runtime module is present
    internal class UnityLocalizationKeyProvider : IOptionsKeyProvider
    {
        public IEnumerable<string> GetKeys()
        {
            foreach (string guid in AssetDatabase.FindAssets($"t:{nameof(ResourceTableCollection)}"))
            {
                ResourceTableCollection? collection = AssetDatabase.LoadAssetAtPath<ResourceTableCollection>(AssetDatabase.GUIDToAssetPath(guid));
                if (collection == null || collection.SharedData == null) continue;
                ResourceTable? table = collection.Tables.Count > 0 ? collection.Tables[0] : null;

                foreach (SharedTableData.SharedTableEntry entry in collection.SharedData.Entries)
                {
                    // Collections can mix string and asset entries; only strings are text
                    if (table?.GetEntry(entry.Id) is { } tableEntry && tableEntry is not StringEntry) continue;
                    yield return $"{collection.TableCollectionName}/{entry.Key}";
                }
            }
        }
    }
}