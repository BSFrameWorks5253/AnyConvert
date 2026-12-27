using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → DDS.</summary>
public sealed class IcnsToDdsLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to DDS";
}
