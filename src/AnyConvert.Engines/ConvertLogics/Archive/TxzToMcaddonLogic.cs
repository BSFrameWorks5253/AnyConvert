using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.XZ → Minecraft add-on.</summary>
public sealed class TxzToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "txz";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.XZ to Minecraft add-on";
}
