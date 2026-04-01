using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Boberhead;

public class PopeNpc : MonoBehaviour
{
    public static void Init(GameObject gameObject)
    {
        if (gameObject.GetComponent<PopeNpc>() == null)
        {
            gameObject.AddComponent<PopeNpc>();
            gameObject.transform.SetEulerAngles(0f, 0f, -20f);
            gameObject.transform.localScale = new Vector3(0.35f, 0.35f, 1f);
        }
    }

    public void Start()
    {
        AddDialoguerEvents();
    }

    public void OnDestroy()
    {
        RemoveDialoguerEvents();
    }

    public void AddDialoguerEvents()
    {
        Dialoguer.events.onMessageEvent += OnDialoguerMessageEvent;
    }

    public void RemoveDialoguerEvents()
    {
        Dialoguer.events.onMessageEvent -= OnDialoguerMessageEvent;
    }

    public void OnDialoguerMessageEvent(string message, string metadata)
    {
        if (message == "Pope")
        {
            switch (metadata)
            {
                case "Yes":
                    CharmPierog.Unlock();
                    break;
                case "No":
                    Bober.Load(this);
                    break;
            }
        }
    }
}
