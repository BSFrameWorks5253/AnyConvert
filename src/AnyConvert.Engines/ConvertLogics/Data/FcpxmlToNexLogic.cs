using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro XML → NEXUS.</summary>
public sealed class FcpxmlToNexLogic : ConversionPairLogicBase
{
    public override string From => "fcpxml";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro XML to NEXUS";
}
