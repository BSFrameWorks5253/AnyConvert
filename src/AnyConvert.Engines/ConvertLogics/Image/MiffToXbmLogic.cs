using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → XBM.</summary>
public sealed class MiffToXbmLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to XBM";
}
