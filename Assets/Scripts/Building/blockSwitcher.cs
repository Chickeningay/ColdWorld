using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class blockSwitcher : MonoBehaviour
{
    public List<Sprite> mats;
    public InputActionAsset inputActionAsset;
    public int chosenAction;
    private InputAction numberInput;

    Image img;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        img = GetComponent<Image>();
        numberInput = inputActionAsset.FindAction("Player/Digits");
    }

    // Update is called once per frame
    void Update()
    {
        if (numberInput.WasPressedThisFrame())
        {
            chosenAction = numberInput.activeControl == null
                ? 0
                : int.Parse(numberInput.activeControl.name);
        }
        img.sprite =  mats[chosenAction-1];
    }
}
