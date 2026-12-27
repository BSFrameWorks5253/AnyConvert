using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro XML → FASTA.</summary>
public sealed class FcpxmlToFastaLogic : ConversionPairLogicBase
{
    public override string From => "fcpxml";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro XML to FASTA";
}
