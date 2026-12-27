using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for RIS references → GenBank.</summary>
public sealed class RisToGbLogic : ConversionPairLogicBase
{
    public override string From => "ris";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "RIS references to GenBank";
}
