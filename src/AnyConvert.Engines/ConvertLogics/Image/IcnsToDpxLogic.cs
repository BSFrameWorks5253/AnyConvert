using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → DPX.</summary>
public sealed class IcnsToDpxLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to DPX";
}
