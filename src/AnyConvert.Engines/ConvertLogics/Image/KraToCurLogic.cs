using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → CUR.</summary>
public sealed class KraToCurLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to CUR";
}
