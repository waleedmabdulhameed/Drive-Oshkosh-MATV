using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EngineAndElectricity : MonoBehaviour
{
    [Header("Vehicle Lights Game Objects:")]
    [SerializeField] Light rHeadLight;
    [SerializeField] Light lHeadLigh;
    [SerializeField] Light rTailLight;
    [SerializeField] Light lTailLigh;
    [SerializeField] Light EL8;
    [SerializeField] Light EL9;
    [SerializeField] Light EL5;
    [SerializeField] Light EL6;
    [SerializeField] Light EL2;
    [SerializeField] Light EL3;
    [SerializeField] float ELIntensity = 0f;
    [SerializeField] GameObject rightReflectors;
    [SerializeField] GameObject leftReflectors;
    [SerializeField] private float reflectorsDelay;
    [SerializeField] private float strobeOnTime;
    [SerializeField] private float strobeOffTime;

    private bool isEngineOn;
    private bool isElectricityOn;
    private bool reflectorCoroutineRunning = false;
    private VehicleDrivingConfig myVDC;
    private AudioManager myAudioManager;
    private Coroutine[] strobeCoroutines = new Coroutine[6];  

    private void Start()
    {
        myVDC = GetComponent<VehicleDrivingConfig>();
        myAudioManager = FindFirstObjectByType<AudioManager>();
        rightReflectors.SetActive(false);
        leftReflectors.SetActive(false);
        ELIntensityReset(EL8);
        ELIntensityReset(EL9);
        ELIntensityReset(EL5);
        ELIntensityReset(EL6);
        ELIntensityReset(EL2);
        ELIntensityReset(EL3);
    }
    //Engine On / Off
    public void EngineOnOff()
    {
        isEngineOn = !isEngineOn;
        print($"Engine State is: {isEngineOn}");
    }

    public bool ReturnEngineState()
    {
        return isEngineOn;
    }

    //Head and Tail lights
    public void SetLights(float hL, float tL)
    {
        rHeadLight.intensity = hL;
        lHeadLigh.intensity = hL;
        rTailLight.intensity = tL;
        lTailLigh.intensity = tL;
    }

    public void SetLightColor() //make taillights white when backing up
    {
        rTailLight.color = Color.white;
        lTailLigh.color = Color.white;
    }
    public void SetLightColorBack() //make taillights red if not backing up
    {
        ColorUtility.TryParseHtmlString("#E22525", out Color myColor);
        rTailLight.color = myColor;
        lTailLigh.color = myColor;
    }

    //Reflectors
    public void RightReflectorsOn()
    {
        if (!reflectorCoroutineRunning)
        {
            StartCoroutine(RReflectorsDelay());
        }
    }
    public void LeftReflectorsOn()
    {
        if (!reflectorCoroutineRunning)
        {
            StartCoroutine(LReflectorsDelay());
        }
    }
    public void BothReflectorsOn()
    {
        if (!reflectorCoroutineRunning)
        {
            StartCoroutine(BReflectorsDelay());
        }
    }

    IEnumerator RReflectorsDelay()
    {
        reflectorCoroutineRunning = true;
        myAudioManager.PlayReflectorSound();
        while (myVDC.ReturnRRS())
        {
            rightReflectors.SetActive(true);
            yield return new WaitForSeconds(reflectorsDelay);
            rightReflectors.SetActive(false);
            yield return new WaitForSeconds(reflectorsDelay);
        }
        rightReflectors.SetActive(false);
        reflectorCoroutineRunning = false;
        myAudioManager.StopReflectorSound();
    }
    IEnumerator LReflectorsDelay()
    {
        reflectorCoroutineRunning = true;
        myAudioManager.PlayReflectorSound();
        while (myVDC.ReturnLRS())
        {
            leftReflectors.SetActive(true);
            yield return new WaitForSeconds(reflectorsDelay);
            leftReflectors.SetActive(false);
            yield return new WaitForSeconds(reflectorsDelay);
        }
        rightReflectors.SetActive(false);
        reflectorCoroutineRunning = false;
        myAudioManager.StopReflectorSound();
    }
    IEnumerator BReflectorsDelay()
    {
        reflectorCoroutineRunning = true;
        myAudioManager.PlayReflectorSound();
        while (myVDC.ReturnBRS())
        {
            rightReflectors.SetActive(true);
            leftReflectors.SetActive(true);
            yield return new WaitForSeconds(reflectorsDelay);
            rightReflectors.SetActive(false);
            leftReflectors.SetActive(false);
            yield return new WaitForSeconds(reflectorsDelay);
        }
        rightReflectors.SetActive(false);
        leftReflectors.SetActive(false);
        reflectorCoroutineRunning = false;
        myAudioManager.StopReflectorSound();
    }

    //Extra Lights Handler
    public void ELSwitch()
    {
        int key = myVDC.GetSelectedEL();
        int index = ELIndexFromKey(key);
        if (index == -1)
        {
            return;
        }
        myVDC.ELStates[index] = !myVDC.ELStates[index];
        print($"Extra light {key} is now {myVDC.ELStates[index]}");
        switch (key)
        {
            case 8:
                ApplyELState(EL8, index);
                    break;
            case 9:
                ApplyELState(EL9, index);
                break;
            case 5:
                ApplyELState(EL5, index);
                break;
            case 6:
                ApplyELState(EL6, index);
                break;
            case 2:
                ApplyELState(EL2, index);
                break;
            case 3:
                ApplyELState(EL3, index);
                break;
            default:
                break;
        }
    }

    private void ApplyELState(Light l, int index)
    {
        l.intensity = myVDC.ELStates[index] ? ELIntensity : 0f;
    }

    private void ELIntensityReset(Light l)
    {
        l.intensity = 0f;
    }
    private int ELIndexFromKey(int key)
    {
        switch (key)
        {
            case 8: return 0;
            case 9: return 1;
            case 5: return 2;
            case 6: return 3;
            case 2: return 4;
            case 3: return 5;
            default: return -1;
        }
    }

    //strobe
    // Store coroutine references for each light
    public void ELSwitchStrobe()
    {
        int key = myVDC.GetSelectedEL();
        int index = ELIndexFromKey(key);
        if (index == -1) return;

        // Toggle strobe state for this specific light
        myVDC.ELStrobeStates[index] = !myVDC.ELStrobeStates[index];
        print($"Extra Light {key} strobe is now {myVDC.ELStrobeStates[index]}");

        switch (key)
        {
            case 8: ApplyStrobeState(EL8, index); break;
            case 9: ApplyStrobeState(EL9, index); break;
            case 5: ApplyStrobeState(EL5, index); break;
            case 6: ApplyStrobeState(EL6, index); break;
            case 2: ApplyStrobeState(EL2, index); break;
            case 3: ApplyStrobeState(EL3, index); break;
        }
    }

    private void ApplyStrobeState(Light l, int index)
    {
        if (myVDC.ELStrobeStates[index])
        {
            // Start strobe and save the reference
            ColorUtility.TryParseHtmlString("#FFF600", out Color strobeColor);
            l.color = strobeColor;
            strobeCoroutines[index] = StartCoroutine(StrobeMode(l));
        }
        else
        {
            // Stop strobe using the saved reference and reset light
            l.color = Color.white;
            if (strobeCoroutines[index] != null)
            {
                StopCoroutine(strobeCoroutines[index]);
                strobeCoroutines[index] = null;
            }
            l.intensity = 0f;
        }
    }

    // Loops continuously until stopped
    IEnumerator StrobeMode(Light lc)
    {
        while (true)
        {
            lc.intensity = ELIntensity;
            yield return new WaitForSeconds(strobeOnTime);
            lc.intensity = 0f;
            yield return new WaitForSeconds(strobeOffTime);
        }
    }
}