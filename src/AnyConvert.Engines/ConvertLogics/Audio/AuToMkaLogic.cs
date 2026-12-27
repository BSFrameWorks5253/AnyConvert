using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → MKA.</summary>
public sealed class AuToMkaLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to MKA";
}
