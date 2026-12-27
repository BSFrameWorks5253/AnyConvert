using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → HEIC.</summary>
public sealed class PcxToHeicLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to HEIC";
}
