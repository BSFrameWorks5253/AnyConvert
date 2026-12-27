using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → PSB.</summary>
public sealed class ExrToPsbLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to PSB";
}
