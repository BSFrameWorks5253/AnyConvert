using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → PSD.</summary>
public sealed class JxrToPsdLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to PSD";
}
