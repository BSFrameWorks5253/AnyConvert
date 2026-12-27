using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → XBM.</summary>
public sealed class CurToXbmLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to XBM";
}
