using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class CameraHelper
{
    public static Camera Current
    {
        get { return current; }
    }

    private static Camera current;

    public static void SetupCurrent(Camera newCamera)
    {
        SetupCurrent(newCamera, false);
    }

    public static void SetupCurrent(Camera newCamera, bool inActiveWholeGameObject)
    {
        if (current == newCamera)
        {
            if (current != null && !current.isActiveAndEnabled)
            {
                current.gameObject.SetActive(true);
                current.enabled = true;
            }
            return;
        }

        if (current == null)
        {
            if (Camera.current != null)
                current = Camera.current;
            else if (Camera.main != null)
                current = Camera.main;
        }

        if (current != null)
        {
            if (inActiveWholeGameObject)
                current.gameObject.SetActive(false);
            else
                current.enabled = false;
        }

        bool changeActive = false;

        if (inActiveWholeGameObject && !newCamera.gameObject.activeSelf)
        {
            newCamera.gameObject.SetActive(true);
            changeActive = true;
        }
        
        if (newCamera.gameObject.activeInHierarchy)
        {            
            if (inActiveWholeGameObject)
                newCamera.gameObject.SetActive(true);

            newCamera.enabled = true;
        }            
        else
        {
            if (changeActive)
                newCamera.gameObject.SetActive(false);

            throw new ArgumentException(string.Format("Objekt '{0}' s kamerou neni aktivni ve scene.", current.gameObject));
        }
            

        current = newCamera;
    }
}
