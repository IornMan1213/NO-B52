using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace B52Systems
{
    /// <summary>
    /// The plugin's own keys (gear crab, help card). BepInEx's KeyboardShortcut.IsDown() says no while any key or
    /// joystick button outside the shortcut is held, so crab did nothing while a rudder or throttle key was held, and
    /// never with a throttle whose switches read as held buttons. Here only the shortcut's own keys count: its main key
    /// pressed this frame and its modifiers held, whatever else is down.
    /// </summary>
    internal static class Keys
    {
        public static bool Down(ConfigEntry<KeyboardShortcut> key)
        {
            var k = key?.Value ?? KeyboardShortcut.Empty;
            return k.MainKey != KeyCode.None && UnityInput.Current.GetKeyDown(k.MainKey)
                && k.Modifiers.All(m => UnityInput.Current.GetKey(m));
        }
    }
}
