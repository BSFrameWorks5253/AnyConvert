using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for ACT (Adobe Color Table) → GPL (GIMP palette).</summary>
public sealed class ActToGplLogic : ConversionPairLogicBase
{
    public override string From => "act";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "ACT (Adobe Color Table) to GPL (GIMP palette)";
}
