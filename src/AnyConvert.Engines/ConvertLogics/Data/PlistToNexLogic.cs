using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Property list → NEXUS.</summary>
public sealed class PlistToNexLogic : ConversionPairLogicBase
{
    public override string From => "plist";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Property list to NEXUS";
}
