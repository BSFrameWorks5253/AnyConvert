using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → MNG.</summary>
public sealed class KraToMngLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to MNG";
}
