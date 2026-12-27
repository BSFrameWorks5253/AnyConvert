using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → MIFF.</summary>
public sealed class MngToMiffLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to MIFF";
}
