using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → PFM.</summary>
public sealed class KraToPfmLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to PFM";
}
