using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for AAB (Android App Bundle) → Garry's Mod addon (GMA).</summary>
public sealed class AabToGmaLogic : ConversionPairLogicBase
{
    public override string From => "aab";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "AAB (Android App Bundle) to Garry's Mod addon (GMA)";
}
