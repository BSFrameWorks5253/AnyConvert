using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → DPX.</summary>
public sealed class KraToDpxLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to DPX";
}
