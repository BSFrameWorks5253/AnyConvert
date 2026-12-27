using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → HEIC.</summary>
public sealed class IcoToHeicLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to HEIC";
}
