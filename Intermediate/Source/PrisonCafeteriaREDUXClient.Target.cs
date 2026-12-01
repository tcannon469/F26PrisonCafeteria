using UnrealBuildTool;

public class PrisonCafeteriaREDUXClientTarget : TargetRules
{
	public PrisonCafeteriaREDUXClientTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Client;
		ExtraModuleNames.Add("PrisonCafeteriaREDUX");
	}
}
