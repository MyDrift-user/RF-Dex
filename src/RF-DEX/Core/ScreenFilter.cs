namespace RF_DEX.Core;

/// <summary>
/// Applies a red-shift colour filter system-wide via the Windows Magnification
/// API (MagSetFullscreenColorEffect).
///
/// • No overlay window — nothing to click on/through.
/// • No gamma-ramp cap — can go to 100 % red.
/// • Applied at the DWM compositor level; removed automatically on process exit.
/// </summary>
public static class ScreenFilter
{
    private static bool _initialised;
    private static bool _isActive;
    private static int  _strength = 30;

    public static bool IsActive => _isActive;
    public static int  Strength => _strength;

    // ── Public API ──────────────────────────────────────────────────────

    /// <summary>
    /// Apply a red-shift filter.  <paramref name="strength"/> is 0–100
    /// where 100 = pure red (green and blue fully removed).
    /// </summary>
    public static bool Apply(int strength)
    {
        if (!EnsureInit()) return false;

        _strength = Math.Clamp(strength, 0, 100);

        // How much green/blue to keep (1.0 = normal, 0.0 = none)
        float keep = 1.0f - (_strength / 100.0f);

        // Identity matrix with green/blue channels scaled down:
        //   R' = 1·R + 0·G + 0·B + 0·A + 0
        //   G' = 0·R + keep·G + 0·B + 0·A + 0
        //   B' = 0·R + 0·G + keep·B + 0·A + 0
        //   A' = 0·R + 0·G + 0·B + 1·A + 0
        //    1 = 0    + 0    + 0    + 0   + 1
        var effect = new MagnificationApi.ColorEffect
        {
            transform = new float[]
            {
                1.0f, 0,    0,    0, 0,
                0,    keep, 0,    0, 0,
                0,    0,    keep, 0, 0,
                0,    0,    0,    1, 0,
                0,    0,    0,    0, 1
            }
        };

        bool ok = MagnificationApi.MagSetFullscreenColorEffect(ref effect);
        if (ok) _isActive = true;
        return ok;
    }

    /// <summary>
    /// Remove the filter (restore identity matrix).
    /// </summary>
    public static bool Reset()
    {
        if (!_initialised) return true;

        var identity = new MagnificationApi.ColorEffect
        {
            transform = new float[]
            {
                1, 0, 0, 0, 0,
                0, 1, 0, 0, 0,
                0, 0, 1, 0, 0,
                0, 0, 0, 1, 0,
                0, 0, 0, 0, 1
            }
        };

        bool ok = MagnificationApi.MagSetFullscreenColorEffect(ref identity);
        if (ok) _isActive = false;
        return ok;
    }

    /// <summary>
    /// Toggle filter on / off, keeping the last-used strength.
    /// </summary>
    public static void Toggle()
    {
        if (_isActive) Reset();
        else           Apply(_strength);
    }

    /// <summary>
    /// Shut down the Magnification API (call on app exit).
    /// </summary>
    public static void Shutdown()
    {
        Reset();
        if (_initialised)
        {
            MagnificationApi.MagUninitialize();
            _initialised = false;
        }
    }

    // ── Helpers ─────────────────────────────────────────────────────────

    private static bool EnsureInit()
    {
        if (_initialised) return true;
        _initialised = MagnificationApi.MagInitialize();
        return _initialised;
    }
}
