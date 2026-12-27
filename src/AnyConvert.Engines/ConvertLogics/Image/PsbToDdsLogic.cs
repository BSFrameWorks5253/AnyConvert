using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → DDS.</summary>
public sealed class PsbToDdsLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to DDS";
}
