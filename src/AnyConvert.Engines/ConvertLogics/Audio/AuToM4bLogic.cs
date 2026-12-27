using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → M4B.</summary>
public sealed class AuToM4bLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to M4B";
}
