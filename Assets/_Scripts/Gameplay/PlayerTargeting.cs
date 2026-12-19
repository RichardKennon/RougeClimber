using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerTargeting : MonoBehaviour
{
    public InputActionReference cycleTargetAction;

    public bool IsLockedOn { get; private set;}

    private List<EnemyTarget> enemies = new List<EnemyTarget>();

    private int currentIndex = -1;

    private EnemyTarget previousTarget;

    //Color gray73 = new Color(0.7294f, 0.7294f, 0.7294f, 1f);

    public bool RenderAll = true;

    public EnemyTarget CurrentTarget
    {
        get
        {
            if (currentIndex < 0 || currentIndex >= enemies.Count)
            {
                return null;
            }

            return enemies[currentIndex];
        }
    }

    public EnemyTarget LockedTarget
    {
        get
        {
            if (currentIndex < 0 || currentIndex >= enemies.Count)
            {
                return null;
            }

            return enemies[currentIndex];
        }
    }

    public void ToggleLock()
    {
        if (CurrentTarget == null)
        {
            return;
        }

        IsLockedOn = !IsLockedOn;

        if (IsLockedOn)
        {
            Debug.Log("Locked: " + LockedTarget.name);
        }
        else
        {
            Debug.Log("Locked Released");
        }
    }

    void Start()
    {
        RefreshTargets();
        Debug.Log("Enemies Found: " + enemies.Count);
    }

    void Update()
    {
        /*
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            Debug.Log("Tab Pressed");
        }
        */

        if (cycleTargetAction.action.triggered)
        {
            //Debug.Log("Cycle Target Action");
            CycleTarget();
        }
    }

    public void RefreshTargets()
    {
        enemies.Clear();

        EnemyTarget[] foundTargets = FindObjectsByType<EnemyTarget>(FindObjectsInactive.Include);

        enemies.AddRange(foundTargets);
    }

    public void CycleTarget()
    {
        if (enemies.Count == 0)
        {
            return;
        }

        //Reset Previous Color
        if (previousTarget != null)
        {
            previousTarget.SetTargeted(false);
        }

        currentIndex++;

        if (currentIndex >= enemies.Count)
        {
            ClearTarget();
            return;
        }

        previousTarget = CurrentTarget;

        //Debug.Log("Target Selected: " + CurrentTarget.name);

        CurrentTarget.SetTargeted(true);
    }

    public void ClearTarget()
    {
        if (previousTarget != null)
        {
            previousTarget.SetTargeted(false);
        }

        currentIndex = -1;
        previousTarget = null;
        IsLockedOn = false;
        
        Debug.Log("Target Cleared");
    }
/*
/// <summary>
/// Cycles through the list of enemies and sets the current target to the next one in the list, also changes the color of the current target to red and resets the previous target's color to gray.
/// </summary>
    public void CycleTarget()
    {
        if (enemies.Count == 0)
        {
            return;
        }
        
        if (RenderAll)
        {
            ColorAll();
        }
        else
        {
            ColorOnly();
        }
    }

/// <summary>
/// May not work correct, return here!
/// </summary>
    public void ClearTarget()
    {
        if (previousTarget != null && RenderAll)
        {
            var oldR = previousTarget.GetComponentsInChildren<Renderer>();

            foreach (var Rend in oldR)
            {
                Rend.material.SetColor("_BaseColor", gray73);
            }
        } 
        else if (previousTarget != null && !RenderAll)
        {
            Renderer oldR = previousTarget.GetComponent<Renderer>();

            if (oldR != null)
            {
                oldR.material.SetColor("_BaseColor", gray73);
            }
        }

        currentIndex = -1;
        previousTarget = null;
        IsLockedOn = false;
        Debug.Log("Target Cleared");
    }

    public void ColorAll()
    {
        //Reset Previous Color
        if (previousTarget != null)
        {
            var oldR = previousTarget.GetComponentsInChildren<Renderer>();

            if (oldR != null)
            {
                foreach (var Rend in oldR)
                {
                    Rend.material.SetColor("_BaseColor", gray73);
                }
            }
            
        }

        currentIndex++;

        if (currentIndex >= enemies.Count)
        {
            ClearTarget();
            return;
        }

        previousTarget = CurrentTarget;
        
        /// Renderer was changed to var both here and for oldR because 
        ///I couldn't find any other way to cycle through every Renderer 
        ///component in the prefab.
        if (CurrentTarget != null)
        {        
            var r = CurrentTarget.GetComponentsInChildren<Renderer>();

            if (r != null)
            {
                foreach (var Rend in r)
                {
                    Rend.material.SetColor("_BaseColor", Color.red);
                }
            }
        }


        
    }

    public void ColorOnly()
    {
            if (enemies.Count == 0)
        {
            return;
        }

        //Rest Previous Color
        if (previousTarget != null)
        {
            Renderer oldR = previousTarget.GetComponent<Renderer>();

            if (oldR != null)
            {
                oldR.material.SetColor("_BaseColor", gray73);
            }
        }

        currentIndex++;

        if (currentIndex >= enemies.Count)
        {
            ClearTarget();
            return;
        }

        previousTarget = CurrentTarget;
        if (CurrentTarget != null)
        {
            Debug.Log("Target Selected: " + CurrentTarget.name);

            Renderer r = CurrentTarget.GetComponent<Renderer>();            
            r.material.SetColor("_BaseColor", Color.red);
        }
    }
    */
}