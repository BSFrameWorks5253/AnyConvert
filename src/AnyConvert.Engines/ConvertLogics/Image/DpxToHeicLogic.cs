using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → HEIC.</summary>
public sealed class DpxToHeicLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to HEIC";
}
