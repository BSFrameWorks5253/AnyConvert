using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → DDS.</summary>
public sealed class SgiToDdsLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to DDS";
}
