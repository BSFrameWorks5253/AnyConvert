using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → QOI.</summary>
public sealed class CurToQoiLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to QOI";
}
