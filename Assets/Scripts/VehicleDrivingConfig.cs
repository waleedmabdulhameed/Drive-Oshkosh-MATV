using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class VehicleDrivingConfig : MonoBehaviour
{
    private bool crabSteering = false;
    private bool diffLock = false;
    private bool lightsOn = false;
    private bool rightReflectorOn = false;
    private bool leftReflectorOn = false;
    private bool bothrefs = false;
    private bool highBeam = false;
    private bool isELMode = false;
    private int selectedEL = -1;

    public bool[] ELStates = new bool[6];
    public bool[] ELStrobeStates = new bool[6];
    //Steering
    public bool ActivateCrabSteering()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            crabSteering = !crabSteering;
            print($"Crab Steering State Switched: {crabSteering}");
        }
        return crabSteering;
    }

    public bool ActivateDiffLock()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            diffLock = !diffLock;
            print($"DiffLock State Switched: {diffLock}");
        }
        return diffLock;
    }
    //Lights
    public bool EngageLights()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            lightsOn = !lightsOn;
            print($"Vehicle lights are now: {lightsOn}");
        }
        return lightsOn;
    }
    public bool LightsSetter(bool condition)
    {
        lightsOn = condition;
        return lightsOn;
    }

    public bool EngageHighBeam()
    {
        if (Input.GetKeyDown(KeyCode.Alpha2) && lightsOn)
        {
            highBeam = !highBeam;
            print($"High Beam lights are: {highBeam}");
        }
        return highBeam;
    }
    public bool HighBeamSetter(bool condition)
    {
        highBeam = condition;
        return highBeam;
    }
    //Reflectors
    public void EngageRightReflectors()
    {
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            rightReflectorOn = !rightReflectorOn;
            print($"Right Reflectors are: {rightReflectorOn}");
        }
    }
    public bool ReturnRRS()
    {
        return rightReflectorOn;
    }    

    public void EngageLeftReflectors()
    {
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            leftReflectorOn = !leftReflectorOn;
            print($"Left Reflectors are: {leftReflectorOn}");
        }
    }
    public bool ReturnLRS()
    {
        return leftReflectorOn;
    }

    public void EngageBothReflectors()
    {
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            bothrefs = !bothrefs;
            print($"bothrefs are {bothrefs}");
        }
    }
    public bool ReturnBRS()
    {
        return bothrefs;
    }

    //Extra Lights
    public bool EnterExtraLightsMode()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            isELMode = !isELMode;
            print($"Extra Lights Mode is: {isELMode}");
            selectedEL = -1;
        }
        return isELMode;
    }
    public int SetSelectedEL(int value)
    {
        selectedEL = value;
        return selectedEL;
    }
    public int GetSelectedEL()
        { return selectedEL; }
}
