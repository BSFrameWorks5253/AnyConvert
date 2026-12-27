using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for FBX → PLY.</summary>
public sealed class FbxToPlyLogic : ConversionPairLogicBase
{
    public override string From => "fbx";
    public override string To => "ply";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "FBX to PLY";
}
