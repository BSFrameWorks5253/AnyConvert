using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → MNG.</summary>
public sealed class IcnsToMngLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to MNG";
}
