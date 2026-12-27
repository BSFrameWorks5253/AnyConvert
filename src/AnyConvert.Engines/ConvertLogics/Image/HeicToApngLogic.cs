using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → APNG.</summary>
public sealed class HeicToApngLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to APNG";
}
