using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for MicroDVD → ASS.</summary>
public sealed class SubToAssLogic : ConversionPairLogicBase
{
    public override string From => "sub";
    public override string To => "ass";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "MicroDVD to ASS";
}
