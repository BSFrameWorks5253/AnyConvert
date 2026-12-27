using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → PSB.</summary>
public sealed class IcnsToPsbLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to PSB";
}
