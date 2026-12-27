using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → DPX.</summary>
public sealed class PcxToDpxLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to DPX";
}
