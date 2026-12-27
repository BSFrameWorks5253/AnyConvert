using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for AI → EMF.</summary>
public sealed class AiToEmfLogic : ConversionPairLogicBase
{
    public override string From => "ai";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "AI to EMF";
}
