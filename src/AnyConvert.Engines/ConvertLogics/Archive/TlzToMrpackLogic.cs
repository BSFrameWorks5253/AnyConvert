using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → Modrinth modpack.</summary>
public sealed class TlzToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to Modrinth modpack";
}
