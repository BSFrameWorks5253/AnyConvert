using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → PSD.</summary>
public sealed class XbmToPsdLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to PSD";
}
