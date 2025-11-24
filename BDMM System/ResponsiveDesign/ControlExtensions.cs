using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;

public static class ControlExtensions
{
    private static readonly Dictionary<Control, Rectangle> _initialBounds
        = new Dictionary<Control, Rectangle>();

    public static void StoreInitialBounds(this Control ctrl)
    {
        if (!_initialBounds.ContainsKey(ctrl))
            _initialBounds.Add(ctrl, ctrl.Bounds);
    }

    public static Rectangle GetInitialBounds(this Control ctrl)
    {
        return _initialBounds.ContainsKey(ctrl) ? _initialBounds[ctrl] : ctrl.Bounds;
    }
}
