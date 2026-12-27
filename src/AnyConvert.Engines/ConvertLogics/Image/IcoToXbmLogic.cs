using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → XBM.</summary>
public sealed class IcoToXbmLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to XBM";
}
