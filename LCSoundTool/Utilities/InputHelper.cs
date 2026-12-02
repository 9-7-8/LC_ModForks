using System;
using System.Collections.Generic;
using BepInEx.Configuration;

namespace LCSoundTool.Utilities
{
    public static class InputHelper
    {
        public static Dictionary<string, Keybind> keybinds;

        public static void Initialize()
        {
            keybinds = new Dictionary<string, Keybind>();
        }

        // Runs every frame for each debug keybind: one lookup each (was up to six).
        public static bool CheckInput(string keybind)
        {
            if (keybinds == null || !keybinds.TryGetValue(keybind, out Keybind bind))
                return false;

            if (bind.shortcut.IsDown() && !bind.wasPressed)
                bind.wasPressed = true;

            if (bind.shortcut.IsUp() && bind.wasPressed)
            {
                bind.wasPressed = false;
                bind.onPress?.Invoke();
                return true;
            }
            return false;
        }
    }

    [Serializable]
    public class Keybind
    {
        public KeyboardShortcut shortcut;
        public Action onPress;
        public bool wasPressed;

        public Keybind(KeyboardShortcut shortcut, Action onPress, bool wasPressed = false)
        {
            this.shortcut = shortcut;
            this.onPress = onPress;
            this.wasPressed = wasPressed;
        }
    }
}
