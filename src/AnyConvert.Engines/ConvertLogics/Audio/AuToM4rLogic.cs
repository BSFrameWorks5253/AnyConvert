using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → M4R.</summary>
public sealed class AuToM4rLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to M4R";
}
