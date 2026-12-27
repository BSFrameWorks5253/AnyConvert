using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → PSB.</summary>
public sealed class KraToPsbLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to PSB";
}
