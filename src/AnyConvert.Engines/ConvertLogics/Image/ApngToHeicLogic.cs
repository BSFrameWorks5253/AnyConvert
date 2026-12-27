using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → HEIC.</summary>
public sealed class ApngToHeicLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to HEIC";
}
