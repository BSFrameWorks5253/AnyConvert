using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → MNG.</summary>
public sealed class TgaToMngLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to MNG";
}
