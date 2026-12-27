using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → PSD.</summary>
public sealed class JxlToPsdLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to PSD";
}
