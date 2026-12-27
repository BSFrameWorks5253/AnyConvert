using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → HEIC.</summary>
public sealed class OraToHeicLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to HEIC";
}
