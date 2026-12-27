using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → DDS.</summary>
public sealed class KraToDdsLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to DDS";
}
