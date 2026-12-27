using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → DDS.</summary>
public sealed class ApngToDdsLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to DDS";
}
