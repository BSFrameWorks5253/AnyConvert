using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → MIFF.</summary>
public sealed class HeicToMiffLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to MIFF";
}
