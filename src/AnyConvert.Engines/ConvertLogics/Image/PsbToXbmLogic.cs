using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → XBM.</summary>
public sealed class PsbToXbmLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to XBM";
}
