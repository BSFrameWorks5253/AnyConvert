using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → Paint.NET (PDN).</summary>
public sealed class OraToPdnLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to Paint.NET (PDN)";
}
