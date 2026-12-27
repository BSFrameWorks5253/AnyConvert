using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → PSD.</summary>
public sealed class ExrToPsdLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to PSD";
}
