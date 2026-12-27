using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for KRC → SAMI.</summary>
public sealed class KrcToSmiLogic : ConversionPairLogicBase
{
    public override string From => "krc";
    public override string To => "smi";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "KRC to SAMI";
}
