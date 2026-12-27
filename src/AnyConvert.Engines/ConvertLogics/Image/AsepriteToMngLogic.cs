using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → MNG.</summary>
public sealed class AsepriteToMngLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to MNG";
}
