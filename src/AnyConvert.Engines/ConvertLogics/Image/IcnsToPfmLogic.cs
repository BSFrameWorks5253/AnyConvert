using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → PFM.</summary>
public sealed class IcnsToPfmLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to PFM";
}
