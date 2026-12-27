using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → MNG.</summary>
public sealed class ApngToMngLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to MNG";
}
