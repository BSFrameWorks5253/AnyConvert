using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for RIS references → ACT (Adobe Color Table).</summary>
public sealed class RisToActLogic : ConversionPairLogicBase
{
    public override string From => "ris";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "RIS references to ACT (Adobe Color Table)";
}
