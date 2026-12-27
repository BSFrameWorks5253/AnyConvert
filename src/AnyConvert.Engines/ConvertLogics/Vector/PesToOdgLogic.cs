using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PES → ODG.</summary>
public sealed class PesToOdgLogic : ConversionPairLogicBase
{
    public override string From => "pes";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PES to ODG";
}
