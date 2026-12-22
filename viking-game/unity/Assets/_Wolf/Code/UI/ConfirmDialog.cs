using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Wolf.UI
{
    /// <summary>
    /// A yes/no (or OK-only) question over a screen (UI/Shared/ConfirmDialog.uxml). While open, everything else in its
    /// host is disabled, so keyboard and gamepad focus can't wander behind it; the safe answer has focus first.
    /// The owning screen routes its Cancel to <see cref="Cancel"/> while <see cref="IsOpen"/>.
    /// </summary>
    public sealed class ConfirmDialog
    {
        readonly VisualElement _host, _layer;
        readonly Label _message;
        readonly Button _yes, _no;
        readonly List<VisualElement> _disabled = new List<VisualElement>();
        Action _onYes, _onNo;
        Focusable _before;

        public bool IsOpen { get; private set; }

        public ConfirmDialog(VisualElement host, VisualTreeAsset tree)
        {
            _host = host;
            _layer = tree.Instantiate();
            _layer.AddToClassList("wolf-dialog-layer");
            _layer.AddToClassList("wolf-hidden");
            _message = _layer.Q<Label>("message");
            _yes = _layer.Q<Button>("yes");
            _no = _layer.Q<Button>("no");
            MenuKit.Wire(_yes, () => Close(true), UiSound.Confirm);
            MenuKit.Wire(_no, () => Close(false), UiSound.Back);
            MenuKit.MoveSounds(_layer);
            host.Add(_layer);
        }

        /// <summary>Asks; <paramref name="no"/> null makes it a notice with one button.</summary>
        public void Ask(string message, string yes, string no, Action onYes, Action onNo = null)
        {
            if (IsOpen) Close(false);
            _message.text = message;
            _yes.text = yes;
            _no.text = no ?? "";
            _no.EnableInClassList("wolf-hidden", no == null);
            _onYes = onYes;
            _onNo = onNo;
            _before = _host.focusController?.focusedElement;
            foreach (var child in _host.Children())
                if (child != _layer && child.enabledSelf) { child.SetEnabled(false); _disabled.Add(child); }
            _layer.RemoveFromClassList("wolf-hidden");
            _layer.BringToFront();
            MenuKit.Enter(_layer.Q("dialog"));
            IsOpen = true;
            MenuKit.FocusSoon(no == null ? _yes : _no);
        }

        public void Cancel()
        {
            if (!IsOpen) return;
            MenuKit.Sound(UiSound.Back);
            Close(false);
        }

        void Close(bool yes)
        {
            if (!IsOpen) return;
            IsOpen = false;
            _layer.AddToClassList("wolf-hidden");
            foreach (var e in _disabled) e.SetEnabled(true);
            _disabled.Clear();
            if (_before is VisualElement back) MenuKit.FocusSoon(back); // the callback may move focus on after this
            _before = null;
            var then = yes ? _onYes : _onNo;
            _onYes = _onNo = null;
            then?.Invoke();
        }
    }
}
