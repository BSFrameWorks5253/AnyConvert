using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → Paint.NET (PDN).</summary>
public sealed class JxrToPdnLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to Paint.NET (PDN)";
}
