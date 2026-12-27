using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → MKA.</summary>
public sealed class SwfToMkaLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to MKA";
}
