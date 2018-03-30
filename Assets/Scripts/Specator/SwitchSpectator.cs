using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Assets.Scripts.Specator
{
    [RequireComponent(typeof(SpectatorController))]
    class SwitchSpectator : MonoBehaviour
    {
        private bool spectatorMode = false;

        private void OnEnable()
        {
            SetSpectatorMode(spectatorMode);
        }

        private void OnGUI()
        {
            GUI.Label(new Rect(Screen.width-200, 100, 200, 50), "SpectatorMode: "+spectatorMode);
        }

        private void Update()
        {
            if (Input.GetKeyDown("p"))
            {
                //SetSpectatorMode(!spectatorMode);
            }
        }

        private void SetSpectatorMode(bool value)
        {
            spectatorMode = value;
            FindObjectOfType<SpectatorController>().enabled = value;
        }
    }
}
