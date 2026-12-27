using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → XBM.</summary>
public sealed class MngToXbmLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to XBM";
}
