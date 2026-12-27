using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → OGG.</summary>
public sealed class DssToOggLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to OGG";
}
