using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro XML → vCard.</summary>
public sealed class FcpxmlToVcfLogic : ConversionPairLogicBase
{
    public override string From => "fcpxml";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro XML to vCard";
}
