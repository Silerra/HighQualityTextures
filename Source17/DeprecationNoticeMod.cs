using System;
using Verse;

namespace HighQualityTextures;

public sealed class DeprecationNoticeMod : Mod
{
    private const string GraphicsSettingsUrl = "https://steamcommunity.com/sharedfiles/filedetails/?id=1678847247";
    private const string Status = "RimWorld 1.7 loads DDS textures natively. HighQualityTextures can be removed from your mod list.";
    private readonly DeprecationNoticeSettings settings;

    public DeprecationNoticeMod(ModContentPack content) : base(content)
    {
        Log.Message($"[HighQualityTextures] {Status}");
        settings = GetSettings<DeprecationNoticeSettings>();
        if (!settings.NoticeShown)
        {
            // The startup load event finishes before RimWorld initializes its window stack.
            LongEventHandler.ExecuteWhenFinished(() =>
                LongEventHandler.QueueLongEvent(ShowNotice, null, doAsynchronously: false, exceptionHandler: null));
        }
    }

    private void ShowNotice()
    {
        Find.WindowStack?.Add(new DeprecationNotice(() =>
        {
            settings.NoticeShown = true;
            WriteSettings();
        }));
    }

    private sealed class DeprecationNotice(Action onClosed) : Dialog_MessageBox(
        Status + "\n\nFor optional texture filtering, sharpness and memory profiling, see Graphics Settings.",
        buttonBText: "Graphics Settings",
        buttonBAction: () => SteamUtility.OpenUrl(GraphicsSettingsUrl),
        title: "HighQualityTextures",
        cancelAction: () => { })
    {
        public override void PostClose()
        {
            base.PostClose();
            onClosed();
        }
    }
}

public sealed class DeprecationNoticeSettings : ModSettings
{
    public bool NoticeShown;

    public override void ExposeData()
    {
        Scribe_Values.Look(ref NoticeShown, "noticeShown");
    }
}
