using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → E-AC3.</summary>
public sealed class AuToEac3Logic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to E-AC3";
}
