using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → PSD.</summary>
public sealed class OraToPsdLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to PSD";
}
