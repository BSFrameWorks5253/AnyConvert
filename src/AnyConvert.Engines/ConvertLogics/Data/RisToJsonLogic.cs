using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for RIS references → JSON.</summary>
public sealed class RisToJsonLogic : ConversionPairLogicBase
{
    public override string From => "ris";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "RIS references to JSON";
}
