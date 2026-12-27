using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for RIS references → GPL (GIMP palette).</summary>
public sealed class RisToGplLogic : ConversionPairLogicBase
{
    public override string From => "ris";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "RIS references to GPL (GIMP palette)";
}
