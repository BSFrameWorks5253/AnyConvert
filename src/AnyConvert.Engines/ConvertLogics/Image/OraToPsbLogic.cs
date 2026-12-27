using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → PSB.</summary>
public sealed class OraToPsbLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to PSB";
}
