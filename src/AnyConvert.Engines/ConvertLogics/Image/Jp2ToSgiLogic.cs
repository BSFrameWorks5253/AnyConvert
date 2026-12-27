using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG 2000 → SGI.</summary>
public sealed class Jp2ToSgiLogic : ConversionPairLogicBase
{
    public override string From => "jp2";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG 2000 to SGI";
}
