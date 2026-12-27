using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → MNG.</summary>
public sealed class XbmToMngLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to MNG";
}
