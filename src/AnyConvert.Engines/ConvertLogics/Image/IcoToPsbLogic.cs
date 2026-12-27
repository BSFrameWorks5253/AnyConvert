using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → PSB.</summary>
public sealed class IcoToPsbLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to PSB";
}
