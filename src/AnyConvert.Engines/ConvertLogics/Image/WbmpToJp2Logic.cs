using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → JPEG 2000.</summary>
public sealed class WbmpToJp2Logic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to JPEG 2000";
}
