using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for AAB (Android App Bundle) → GZ.</summary>
public sealed class AabToGzLogic : ConversionPairLogicBase
{
    public override string From => "aab";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "AAB (Android App Bundle) to GZ";
}
