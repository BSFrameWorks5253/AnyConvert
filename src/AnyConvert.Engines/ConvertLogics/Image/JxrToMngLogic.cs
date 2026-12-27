using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → MNG.</summary>
public sealed class JxrToMngLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to MNG";
}
