using Blender.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Boberhead;

public class CharmPierog
{
    public void Init()
    {
        RegisterCharm();
    }

    private void RegisterCharm()
    {
        string charmId = "charm_pierog";
        pierog = EquipRegistries.Charms.Register(charmId, new EquipInfo()
            .SetAtlasPath(Utils.spritesAtlasPath)
            .SetNormalIcons(["pierog_0001", "pierog_0002", "pierog_0003"]));
    }

    public static void GiftOrRemove()
    {
        PlayerId[] playerIds = [PlayerId.PlayerOne, PlayerId.PlayerTwo];
        foreach(PlayerId playerId in playerIds)
        {
            if(pierogUnlocked && !PlayerData.Data.IsUnlocked(playerId, pierog))
            {
                PlayerData.Data.Gift(playerId, pierog);
                PlayerData.SaveCurrentFile();
            }
            if(!pierogUnlocked && PlayerData.Data.IsUnlocked(playerId, pierog))
            {
                PlayerData.Data.inventories.GetPlayer(playerId)._charms.Remove(pierog);
                PlayerData.SaveCurrentFile();
            }
        }
    }

    public static void CheckIfUnlocked()
    {
        string currentDir = Directory.GetCurrentDirectory();
        string targetPath = Path.Combine(currentDir, "femboy.png");
        pierogUnlocked = File.Exists(targetPath);
    }

    public static void Unlock()
    {
        string currentDir = Directory.GetCurrentDirectory();
        string targetPath = Path.Combine(currentDir, "femboy.png");

        if (!File.Exists(targetPath))
        {
            File.WriteAllBytes(targetPath, new byte[0]);
            CheckIfUnlocked();
            GiftOrRemove();
        }
    }

    public static Charm pierog;

    private static bool pierogUnlocked = false;
}
