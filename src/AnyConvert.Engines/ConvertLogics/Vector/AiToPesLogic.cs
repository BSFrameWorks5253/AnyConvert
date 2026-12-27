using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for AI → PES.</summary>
public sealed class AiToPesLogic : ConversionPairLogicBase
{
    public override string From => "ai";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "AI to PES";
}
