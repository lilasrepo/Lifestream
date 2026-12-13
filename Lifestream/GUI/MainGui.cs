using ECommons.Funding;
using ECommons.SimpleGui;

namespace Lifestream.GUI;

internal class MainGui : ConfigWindow
{
    private TitleBarButton CensorButton;
    public MainGui()
    {
        CensorButton = new()
        {
            Icon = !C.CensorConfig.Enabled ? FontAwesomeIcon.Eye : FontAwesomeIcon.EyeSlash,
            Click = x =>
            {
                if(x == ImGuiMouseButton.Left)
                {
                    C.CensorConfig.Enabled = !C.CensorConfig.Enabled;
                }

                CensorButton.Icon = !C.CensorConfig.Enabled ? FontAwesomeIcon.Eye : FontAwesomeIcon.EyeSlash;
            },
            IconOffset = new(1, 1),
            ShowTooltip = () => ImGuiEx.Tooltip(TcLoc.T("Censor character names."))
        };
        TitleBarButtons.Add(CensorButton);
    }

    public override void Draw()
    {
        PatreonBanner.DrawRight();
        ImGuiEx.EzTabBar("LifestreamTabs", PatreonBanner.Text,
            (TcLoc.L("Address Book"), TabAddressBook.Draw, null, true),
            (TcLoc.L("House Registration"), UIHouseReg.Draw, null, true),
            (TcLoc.L("Custom Alias"), TabCustomAlias.Draw, null, true),
            (TcLoc.L("Utility"), TabUtility.Draw, null, true),
            (TcLoc.L("Settings"), UISettings.Draw, null, true),
            (TcLoc.L("Help"), DrawHelp, null, true),
            (TcLoc.L("Debug"), UIDebug.Draw, ImGuiColors.DalamudGrey3, true)
            );
    }

    private static void DrawHelp()
    {
        ImGuiEx.TextWrapped(Lang.Help);
    }
}
