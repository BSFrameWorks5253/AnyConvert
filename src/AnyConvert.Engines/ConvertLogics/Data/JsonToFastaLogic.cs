using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON → FASTA.</summary>
public sealed class JsonToFastaLogic : ConversionPairLogicBase
{
    public override string From => "json";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON to FASTA";
}
