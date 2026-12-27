using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → TGA.</summary>
public sealed class WbmpToTgaLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to TGA";
}
