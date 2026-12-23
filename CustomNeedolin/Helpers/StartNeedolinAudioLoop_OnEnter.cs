using CustomNeedolin.Settings;
using DanielSteginkUtils.Helpers;
using HarmonyLib;
using HutongGames.PlayMaker.Actions;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace CustomNeedolin.Helpers
{
    [HarmonyPatch(typeof(StartNeedolinAudioLoop), "OnEnter")]
    public static class StartNeedolinAudioLoop_OnEnter
    {
        [HarmonyPrefix]
        public static void Prefix(StartNeedolinAudioLoop __instance)
        {
            // Verify we have the right state
            // Normally I would check the FSM name, but apparently its just "FSM"
            if (!__instance.State.Name.Equals("Start Needolin Proper"))
            {
                return;
            }

            if (ConfigSettings.getRandomSong.Value)
            {
                string modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                DirectoryInfo audioFolder = new DirectoryInfo(Path.Combine(modFolder, "audio"));
                List<FileInfo> songFiles = audioFolder.GetFiles().ToList();
                //CustomNeedolin.Instance.Log($"Available songs: {string.Join(", ", songFiles)}");
                if (songFiles.Count > 0)
                {
                    FileInfo song = songFiles.GetRandomElement();
                    NeedolinHelper.ChangeNeedolin(Path.GetFileNameWithoutExtension(song.Name));
                }
            }

            Needolin.ResetAudioClip(__instance.Fsm, true);
        }
    }
}
