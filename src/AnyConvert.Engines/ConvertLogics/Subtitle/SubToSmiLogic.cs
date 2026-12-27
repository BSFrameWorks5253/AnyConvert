using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for MicroDVD → SAMI.</summary>
public sealed class SubToSmiLogic : ConversionPairLogicBase
{
    public override string From => "sub";
    public override string To => "smi";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "MicroDVD to SAMI";
}
