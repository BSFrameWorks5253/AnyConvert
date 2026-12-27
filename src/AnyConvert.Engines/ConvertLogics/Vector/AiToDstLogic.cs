using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for AI → DST.</summary>
public sealed class AiToDstLogic : ConversionPairLogicBase
{
    public override string From => "ai";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "AI to DST";
}
