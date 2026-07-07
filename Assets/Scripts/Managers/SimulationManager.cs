using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SimulationManager : MonoBehaviour
{
    public TMP_Dropdown eclipseDropdown;
    public Slider speedSlider;

    public EclipseController eclipseController;

    public void StartSimulation()
    {
        EclipseType type = (EclipseType)eclipseDropdown.value;
        eclipseController.StartEclipse(type);
    }

    public void ResetSimulation()
    {
        eclipseController.ResetEclipse();
    }
}