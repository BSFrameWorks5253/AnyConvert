using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → JPEG 2000.</summary>
public sealed class SgiToJp2Logic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to JPEG 2000";
}
