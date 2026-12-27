using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → DDS.</summary>
public sealed class DpxToDdsLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to DDS";
}
