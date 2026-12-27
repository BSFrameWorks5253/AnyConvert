using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → CUR.</summary>
public sealed class XbmToCurLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to CUR";
}
