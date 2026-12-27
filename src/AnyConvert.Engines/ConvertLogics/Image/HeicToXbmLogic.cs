using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → XBM.</summary>
public sealed class HeicToXbmLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to XBM";
}
