using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for HAR → GenBank.</summary>
public sealed class HarToGbLogic : ConversionPairLogicBase
{
    public override string From => "har";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "HAR to GenBank";
}
