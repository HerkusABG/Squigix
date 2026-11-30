using System.ComponentModel.Design.Serialization;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.InputSystem;

public class LightManager : InitComponent
{
    //Class used for storing all the relevant information about light.
    //Does NOT handle the activation of interactables.

    //Input class. Activated by space, built-in unity stuff.
    [SerializeField]
    InputActionReference toggle;


    //Physical light object in the scene.
    [SerializeField]
    GameObject Light;

    [SerializeField]
    GameObject MyDirectionalLight;

    //Status of the light (ASLEEP or AWAKE). 
    //Extended functionality, but essentially just a boolean.
    LightStatus Status;

    //The lightRadius class used for actual tracking of interactables.
    LightRadius Radius;

    [SerializeField]
    Renderer SquigixBody;

    [SerializeField]
    Material OnMaterial;

    [SerializeField]
    Material OffMaterial;

    public override void Initialize()
    {
        //Subscribing to the space bar press so that we can toggle the light.
        toggle.action.started += Toggle;

        //Creating the lightstatus class
        Status = new LightStatus();

        //Grabbing the light radius and initializing it.
        Radius = GetComponent<LightRadius>();
        Radius.Initialize(5);
        Radius.enabled = false;
    }


    private void Toggle(InputAction.CallbackContext obj)
    {
        //Just toggling the light, pretty straightforward.
        Status.ToggleStatus();
        Light.SetActive(Status.IsLightAwake());
        MyDirectionalLight.SetActive(!Status.IsLightAwake());
        SFXPlayer.PlaySFX("Lightswitch");
        if (!Status.IsLightAwake())
        {
            Radius.TurnOffOutOfDistanceInteractables();
            SquigixBody.material = OffMaterial;
        }
        else
        {
            SquigixBody.material = OnMaterial;
        }
        Radius.enabled = Status.IsLightAwake();
    }

    public bool IsLightAwakeParent()
    {
        return Status.IsLightAwake();
    }

    void OnDestroy()
    {
        toggle.action.started -= Toggle;
    }
}
