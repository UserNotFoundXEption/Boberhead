using Blender.Content;
using DialoguerCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Boberhead;

public class CustomNpc
{
    public void Init()
    {
        List<AbstractDialoguePhase> phases =
        [
            new BranchedTextPhase("npc_pope_1", ["npc_pope_choice_1", "npc_pope_choice_2"], null, false, null, null, null, null, 0, Rect.zero, [1, 2, 3, 4], 1, 0),
            new SendMessagePhase("Pope", "Yes", [3]),
            new SendMessagePhase("Pope", "No", [4]),
            new TextPhase("npc_pope_response_1", "", false, "YesResponse", null, "", "", 0f, Rect.zero, [5], null, 3, 3),
            new TextPhase("npc_pope_response_2", "", false, "NoResponse", null, "", "", 0f, Rect.zero, [5], null, 4, 4),
            new EndPhase()
        ];

        string id = "npc_pope_dialogue";
        DialoguerDialogues dialogue = SceneRegistries.Dialogues.Register(id,
            new DialoguerDialogue(id, 0,
            new DialoguerVariables([], [], []),
            phases));

        SceneRegistries.MapEntities.Add("Pope", new MapEntityInfo(path,
            ["scene_map_world_1"], new Vector3(-3f, -1f, 0))
                .SetDialogue(dialogue)
                .SetSetupAction(PopeNpc.Init)
                .SetSpeechBubbleOffset(new Vector2(-0.2f, 1.2f)));
    }

    private const string path = "Boberhead:npc";
}
