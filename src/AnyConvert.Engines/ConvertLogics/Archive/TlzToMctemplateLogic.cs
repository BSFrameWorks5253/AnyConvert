using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → Minecraft world template.</summary>
public sealed class TlzToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to Minecraft world template";
}
