using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → DDS.</summary>
public sealed class MiffToDdsLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to DDS";
}
