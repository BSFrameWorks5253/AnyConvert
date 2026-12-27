using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for AAB (Android App Bundle) → TAR.BZ2.</summary>
public sealed class AabToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "aab";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "AAB (Android App Bundle) to TAR.BZ2";
}
