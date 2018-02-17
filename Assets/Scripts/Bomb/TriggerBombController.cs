using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class TriggerBombController : BombController
{
    private bool triggered = false;

    private void Update()
    {
        if (!triggered && hasAuthority && Input.GetButton(Keymap.TriggerBomb))
        {
            CmdBlowUp();
            triggered = true;            
        }
    }

    protected override void SpawnServer(GamePlayer player)
    {
        Utils.SpawnWithAuthority(gameObject, player);
    }
}
