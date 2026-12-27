using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → PSB.</summary>
public sealed class SgiToPsbLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to PSB";
}
