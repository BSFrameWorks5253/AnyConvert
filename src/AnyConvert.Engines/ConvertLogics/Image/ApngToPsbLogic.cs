using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → PSB.</summary>
public sealed class ApngToPsbLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to PSB";
}
