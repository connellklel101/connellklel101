using System;

namespace Wolf.UI
{
    /// <summary>
    /// The settings screen as the title and pause menus see it. The implementation registers itself with
    /// <c>Services.Register&lt;ISettingsScreen&gt;(this)</c> in OnEnable (and unregisters in OnDisable), takes focus and
    /// the Menu map's Cancel while open, and calls <paramref name="onClosed"/> once when it closes.
    /// </summary>
    public interface ISettingsScreen
    {
        void Open(Action onClosed);
    }
}
