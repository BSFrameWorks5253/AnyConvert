using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → Paint.NET (PDN).</summary>
public sealed class ExrToPdnLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to Paint.NET (PDN)";
}
