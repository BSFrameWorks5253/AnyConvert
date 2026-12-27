using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SAMI → ASS.</summary>
public sealed class SmiToAssLogic : ConversionPairLogicBase
{
    public override string From => "smi";
    public override string To => "ass";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SAMI to ASS";
}
