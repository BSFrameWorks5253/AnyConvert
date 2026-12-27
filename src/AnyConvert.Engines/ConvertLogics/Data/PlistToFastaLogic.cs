using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Property list → FASTA.</summary>
public sealed class PlistToFastaLogic : ConversionPairLogicBase
{
    public override string From => "plist";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Property list to FASTA";
}
