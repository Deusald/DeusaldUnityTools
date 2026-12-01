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

using System;
using JetBrains.Annotations;

namespace DeusaldUnityTools
{
    [PublicAPI]
    [Flags]
    public enum OptionPlatforms
    {
        None        = 0,
        Windows     = 1 << 0,
        MacOS       = 1 << 1,
        Linux       = 1 << 2,
        Android     = 1 << 3,
        iOS         = 1 << 4,
        WebGL       = 1 << 5,
        Switch      = 1 << 6,
        PlayStation = 1 << 7,
        Xbox        = 1 << 8,
        Desktop     = Windows | MacOS | Linux,
        Mobile      = Android | iOS,
        Consoles    = Switch | PlayStation | Xbox,
        All         = Desktop | Mobile | WebGL | Consoles
    }

    [PublicAPI]
    public static class OptionPlatformsUtility
    {
        // The platform being built for, so in the editor it follows the active build target
        public static OptionPlatforms Current
        {
            get
            {
                #if UNITY_STANDALONE_WIN
                return OptionPlatforms.Windows;
                #elif UNITY_STANDALONE_OSX
                return OptionPlatforms.MacOS;
                #elif UNITY_STANDALONE_LINUX
                return OptionPlatforms.Linux;
                #elif UNITY_ANDROID
                return OptionPlatforms.Android;
                #elif UNITY_IOS
                return OptionPlatforms.iOS;
                #elif UNITY_WEBGL
                return OptionPlatforms.WebGL;
                #elif UNITY_SWITCH
                return OptionPlatforms.Switch;
                #elif UNITY_PS4 || UNITY_PS5
                return OptionPlatforms.PlayStation;
                #elif UNITY_GAMECORE
                return OptionPlatforms.Xbox;
                #else
                return OptionPlatforms.None;
                #endif
            }
        }
    }
}