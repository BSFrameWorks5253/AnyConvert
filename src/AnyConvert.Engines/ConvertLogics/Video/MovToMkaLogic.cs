using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → MKA.</summary>
public sealed class MovToMkaLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to MKA";
}
