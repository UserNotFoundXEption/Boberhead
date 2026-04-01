using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Boberhead;

public class LevelGameOverGUI_hook
{
    public void Init()
    {
        On.LevelGameOverGUI.In += In;
    }

    public void In(On.LevelGameOverGUI.orig_In orig, LevelGameOverGUI self, bool secretTriggered)
    {
        orig(self, secretTriggered);
        self.bossPortraitImage.transform.SetAsLastSibling();
    }
}
