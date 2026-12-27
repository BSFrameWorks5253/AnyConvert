using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → PFM.</summary>
public sealed class DpxToPfmLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to PFM";
}
