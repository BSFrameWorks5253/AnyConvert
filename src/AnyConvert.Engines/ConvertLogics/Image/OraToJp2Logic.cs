using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → JPEG 2000.</summary>
public sealed class OraToJp2Logic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to JPEG 2000";
}
