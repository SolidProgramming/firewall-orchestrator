using System.Collections.Frozen;
using System.Collections.Immutable;

namespace FWO.Ui.Services.Theme
{
    /// <summary>
    /// The five colours of a theme an admin can change on the settings page.
    /// </summary>
    public enum UiThemeColorSlot
    {
        Brand,
        Nav,
        Heading,
        PageBg,
        TableHead
    }

    /// <summary>
    /// A predefined UI theme: the base values (--fwo-*) it sets and the dark text colours used where white text
    /// would not be readable.
    /// </summary>
    public sealed class UiThemePreset
    {
        /// <summary>Key of the default theme, the original FWO colours.</summary>
        public const string kDefaultKey = "fwo";

        /// <summary>Text colour of the light themes, also the dark text tried on the warning colour.</summary>
        internal const string kLightText = "#1f2933";

        private const string kLightTableHeadText = "#334e68";
        private const string kDarkText = "#0f172a";

        private static readonly FrozenDictionary<string, string> kLightStates = new Dictionary<string, string>
        {
            ["fwo-nav-border"] = "transparent",
            ["fwo-success"] = "#1f7a4d",
            ["fwo-warning"] = "#d99a06",
            ["fwo-danger"] = "#c0392b",
            ["fwo-info"] = "#2a6f97",
            ["fwo-dark"] = "#243447"
        }.ToFrozenDictionary();

        private static readonly UiThemePreset kFwo = Light(kDefaultKey, new()
        {
            ["fwo-brand"] = "#054b8c",
            ["fwo-nav"] = "#054b8c",
            ["fwo-heading"] = "#2684be",
            ["fwo-page-bg"] = "#eef2f6",
            ["fwo-table-head-bg"] = "#e3e9f0",
            ["fwo-surface"] = "#ffffff",
            ["fwo-border"] = "#d3dae2",
            ["fwo-input-border"] = "#c3ccd6",
            ["fwo-text"] = "#1f2933",
            ["fwo-text-muted"] = "#52606d",
            ["fwo-light"] = "#f4f6f8",
            ["fwo-table-line"] = "#e6ebf0"
        });

        private static readonly UiThemePreset kGraphit = Light("graphit", new()
        {
            ["fwo-brand"] = "#0369a1",
            ["fwo-nav"] = "#1e293b",
            ["fwo-heading"] = "#0f172a",
            ["fwo-page-bg"] = "#f8fafc",
            ["fwo-table-head-bg"] = "#f1f5f9",
            ["fwo-surface"] = "#ffffff",
            ["fwo-border"] = "#e2e8f0",
            ["fwo-input-border"] = "#cbd5e1",
            ["fwo-text"] = "#0f172a",
            ["fwo-text-muted"] = "#475569",
            ["fwo-light"] = "#f1f5f9",
            ["fwo-table-line"] = "#e2e8f0"
        });

        private static readonly UiThemePreset kPetrol = Light("petrol", new()
        {
            ["fwo-brand"] = "#0f766e",
            ["fwo-nav"] = "#134e4a",
            ["fwo-heading"] = "#0d9488",
            ["fwo-page-bg"] = "#eff5f4",
            ["fwo-table-head-bg"] = "#dcebe8",
            ["fwo-surface"] = "#ffffff",
            ["fwo-border"] = "#d2e0dd",
            ["fwo-input-border"] = "#bfd3cf",
            ["fwo-text"] = "#17302d",
            ["fwo-text-muted"] = "#4b635f",
            ["fwo-light"] = "#f3f8f7",
            ["fwo-table-line"] = "#e3eeec"
        });

        private static readonly UiThemePreset kViolett = Light("violett", new()
        {
            ["fwo-brand"] = "#6d28d9",
            ["fwo-nav"] = "#2e1065",
            ["fwo-heading"] = "#8b5cf6",
            ["fwo-page-bg"] = "#f5f3fa",
            ["fwo-table-head-bg"] = "#ebe6f5",
            ["fwo-surface"] = "#ffffff",
            ["fwo-border"] = "#ddd6ec",
            ["fwo-input-border"] = "#cbc2e0",
            ["fwo-text"] = "#1e1633",
            ["fwo-text-muted"] = "#5b5170",
            ["fwo-light"] = "#f8f6fc",
            ["fwo-table-line"] = "#ece8f4"
        });

        private static readonly UiThemePreset kNacht = new("nacht", true, kDarkText, kDarkText, new()
        {
            ["fwo-brand"] = "#0ea5e9",
            ["fwo-nav"] = "#1e293b",
            ["fwo-nav-border"] = "#475569",
            ["fwo-heading"] = "#f8fafc",
            ["fwo-page-bg"] = "#0f172a",
            ["fwo-table-head-bg"] = "#272f42",
            ["fwo-surface"] = "#1b2336",
            ["fwo-border"] = "#334155",
            ["fwo-input-border"] = "#475569",
            ["fwo-text"] = "#f8fafc",
            ["fwo-text-muted"] = "#94a3b8",
            ["fwo-light"] = "#272f42",
            ["fwo-table-line"] = "#2a3448",
            ["fwo-success"] = "#22c55e",
            ["fwo-warning"] = "#f59e0b",
            ["fwo-danger"] = "#ef4444",
            ["fwo-info"] = "#38bdf8",
            ["fwo-dark"] = "#64748b"
        });

        private static readonly UiThemePreset kOminous = new("ominous", true, kDarkText, kDarkText, new()
        {
            ["fwo-brand"] = "#78c0e0",
            ["fwo-nav"] = "#14213d",
            ["fwo-nav-border"] = "#475569",
            ["fwo-heading"] = "#ffff3f",
            ["fwo-page-bg"] = "#14213d",
            ["fwo-table-head-bg"] = "#8d91c7",
            ["fwo-surface"] = "#1b2336",
            ["fwo-border"] = "#334155",
            ["fwo-input-border"] = "#475569",
            ["fwo-text"] = "#f8fafc",
            ["fwo-text-muted"] = "#94a3b8",
            ["fwo-light"] = "#272f42",
            ["fwo-table-line"] = "#2a3448",
            ["fwo-success"] = "#22c55e",
            ["fwo-warning"] = "#f59e0b",
            ["fwo-danger"] = "#ef4444",
            ["fwo-info"] = "#38bdf8",
            ["fwo-dark"] = "#64748b"
        });

        private static readonly FrozenDictionary<string, string> kDarkStates = new Dictionary<string, string>
        {
            ["fwo-text"] = "#f8fafc",
            ["fwo-success"] = "#22c55e",
            ["fwo-warning"] = "#f59e0b",
            ["fwo-danger"] = "#ef4444",
            ["fwo-info"] = "#38bdf8",
            ["fwo-dark"] = "#64748b"
        }.ToFrozenDictionary();

        private static readonly UiThemePreset kPurpleLux = Light("purplelux", new()
        {
            ["fwo-brand"] = "#7f39da",
            ["fwo-nav"] = "#bbc1ce",
            ["fwo-heading"] = "#4c5068",
            ["fwo-page-bg"] = "#eff1f5",
            ["fwo-table-head-bg"] = "#e4d2e3",
            ["fwo-surface"] = "#ffffff",
            ["fwo-border"] = "#dcdfe6",
            ["fwo-input-border"] = "#c6cad6",
            ["fwo-text"] = "#1f2233",
            ["fwo-text-muted"] = "#565a70",
            ["fwo-light"] = "#f5f6f9",
            ["fwo-table-line"] = "#e6e8ee"
        });

        private static readonly UiThemePreset kSuperfluous = Dark("superfluous", new()
        {
            ["fwo-brand"] = "#43aa8b",
            ["fwo-nav"] = "#14213d",
            ["fwo-nav-border"] = "#3d5080",
            ["fwo-heading"] = "#fe5f55",
            ["fwo-page-bg"] = "#14213d",
            ["fwo-table-head-bg"] = "#037171",
            ["fwo-surface"] = "#1b2a4a",
            ["fwo-border"] = "#2c3d62",
            ["fwo-input-border"] = "#3d5080",
            ["fwo-text-muted"] = "#a3b1c9",
            ["fwo-light"] = "#22325a",
            ["fwo-table-line"] = "#263659"
        });

        private static readonly UiThemePreset kRoseBerry = Dark("roseberry", new()
        {
            ["fwo-brand"] = "#b97e92",
            ["fwo-nav"] = "#2b0713",
            ["fwo-nav-border"] = "#5c2236",
            ["fwo-heading"] = "#f28078",
            ["fwo-page-bg"] = "#2b0713",
            ["fwo-table-head-bg"] = "#450a1f",
            ["fwo-surface"] = "#3a0f1e",
            ["fwo-border"] = "#4d1a2c",
            ["fwo-input-border"] = "#5c2236",
            ["fwo-text-muted"] = "#c9a7b3",
            ["fwo-light"] = "#451626",
            ["fwo-table-line"] = "#451626"
        });

        private static readonly UiThemePreset kViciousGarden = Dark("viciousgarden", new()
        {
            ["fwo-brand"] = "#59a5d8",
            ["fwo-nav"] = "#253454",
            ["fwo-nav-border"] = "#41557f",
            ["fwo-heading"] = "#e1753b",
            ["fwo-page-bg"] = "#253454",
            ["fwo-table-head-bg"] = "#8b1e3f",
            ["fwo-surface"] = "#1d2944",
            ["fwo-border"] = "#34456b",
            ["fwo-input-border"] = "#41557f",
            ["fwo-text-muted"] = "#a9b6cc",
            ["fwo-light"] = "#2c3c5f",
            ["fwo-table-line"] = "#2c3c5f",
            ["fwo-dark"] = "#8291a8"
        });

        private static readonly UiThemePreset kBourbonBerry = Dark("bourbonberry", new()
        {
            ["fwo-brand"] = "#b97e92",
            ["fwo-nav"] = "#2c0210",
            ["fwo-nav-border"] = "#5c2236",
            ["fwo-heading"] = "#fff8f0",
            ["fwo-page-bg"] = "#3a0819",
            ["fwo-table-head-bg"] = "#1b2335",
            ["fwo-surface"] = "#2e0714",
            ["fwo-border"] = "#5a1a30",
            ["fwo-input-border"] = "#6b2a40",
            ["fwo-text-muted"] = "#c9a7b3",
            ["fwo-light"] = "#4d1328",
            ["fwo-table-line"] = "#4d1328"
        });

        private static readonly UiThemePreset kContemplatedEve = Dark("contemplatedeve", new()
        {
            ["fwo-brand"] = "#d363b9",
            ["fwo-nav"] = "#2c0210",
            ["fwo-nav-border"] = "#5c2236",
            ["fwo-heading"] = "#fff8f0",
            ["fwo-page-bg"] = "#3a0819",
            ["fwo-table-head-bg"] = "#324a5f",
            ["fwo-surface"] = "#2e0714",
            ["fwo-border"] = "#5a1a30",
            ["fwo-input-border"] = "#6b2a40",
            ["fwo-text-muted"] = "#c9a7b3",
            ["fwo-light"] = "#4d1328",
            ["fwo-table-line"] = "#4d1328"
        });

        private static readonly ImmutableArray<UiThemePreset> kAll =
        [
            kFwo, kGraphit, kPetrol, kViolett, kPurpleLux, kNacht, kOminous,
            kSuperfluous, kRoseBerry, kViciousGarden, kBourbonBerry, kContemplatedEve
        ];

        private static readonly FrozenDictionary<UiThemeColorSlot, string> kSlotVariables = new Dictionary<UiThemeColorSlot, string>
        {
            [UiThemeColorSlot.Brand] = "fwo-brand",
            [UiThemeColorSlot.Nav] = "fwo-nav",
            [UiThemeColorSlot.Heading] = "fwo-heading",
            [UiThemeColorSlot.PageBg] = "fwo-page-bg",
            [UiThemeColorSlot.TableHead] = "fwo-table-head-bg"
        }.ToFrozenDictionary();

        private UiThemePreset(string key, bool isDark, string darkTextCandidate, string tableHeadDarkCandidate, Dictionary<string, string> baseValues)
        {
            Key = key;
            IsDark = isDark;
            DarkTextCandidate = darkTextCandidate;
            TableHeadDarkCandidate = tableHeadDarkCandidate;
            BaseValues = baseValues.ToFrozenDictionary();
        }

        /// <summary>Key stored in the configuration (uiTheme).</summary>
        public string Key { get; }

        /// <summary>True for a dark theme, which also sets color-scheme: dark.</summary>
        public bool IsDark { get; }

        /// <summary>Dark text colour for buttons and navigation where white would not be readable.</summary>
        public string DarkTextCandidate { get; }

        /// <summary>Dark text colour for table heads and bars where white would not be readable.</summary>
        public string TableHeadDarkCandidate { get; }

        /// <summary>Base values of the theme, keyed by CSS variable name without the leading "--".</summary>
        public IReadOnlyDictionary<string, string> BaseValues { get; }

        /// <summary>Text key of the theme's display name.</summary>
        public string NameTextKey => $"ui_theme_{Key}";

        /// <summary>All predefined themes, the default first.</summary>
        public static IReadOnlyList<UiThemePreset> All => kAll;

        /// <summary>
        /// Returns the theme with the given key; an unknown key or null gives the default theme.
        /// </summary>
        public static UiThemePreset Get(string? key)
        {
            return kAll.FirstOrDefault(preset => preset.Key == key) ?? kFwo;
        }

        /// <summary>
        /// Returns the CSS variable (without "--") a colour slot sets.
        /// </summary>
        public static string CssVariable(UiThemeColorSlot slot)
        {
            return kSlotVariables[slot];
        }

        private static UiThemePreset Light(string key, Dictionary<string, string> colors)
        {
            foreach ((string name, string value) in kLightStates)
            {
                colors[name] = value;
            }
            return new UiThemePreset(key, false, kLightText, kLightTableHeadText, colors);
        }

        /// <summary>
        /// Creates a dark theme; the text and state colours not set in <paramref name="colors"/> are taken from the
        /// shared dark defaults.
        /// </summary>
        private static UiThemePreset Dark(string key, Dictionary<string, string> colors)
        {
            foreach ((string name, string value) in kDarkStates)
            {
                colors.TryAdd(name, value);
            }
            return new UiThemePreset(key, true, kDarkText, kDarkText, colors);
        }
    }
}
