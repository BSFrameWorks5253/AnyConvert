using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for HAR → GPL (GIMP palette).</summary>
public sealed class HarToGplLogic : ConversionPairLogicBase
{
    public override string From => "har";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "HAR to GPL (GIMP palette)";
}
