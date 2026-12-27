using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GPL (GIMP palette) → NEXUS.</summary>
public sealed class GplToNexLogic : ConversionPairLogicBase
{
    public override string From => "gpl";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GPL (GIMP palette) to NEXUS";
}
