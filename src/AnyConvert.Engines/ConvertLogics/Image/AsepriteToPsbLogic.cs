using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → PSB.</summary>
public sealed class AsepriteToPsbLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to PSB";
}
