using UnityEngine;
using TMPro;
public class InteractPrompt : MonoBehaviour
{
    public TextMeshProUGUI promptText;
    private string defaultText = "[E] Interact";
    void Update()
    {
        RaycastHit hit;
        Transform cam = Camera.main != null ? Camera.main.transform : null;
        if (cam != null && Physics.Raycast(cam.position, cam.forward, out hit, 3f))
        {
            var bus = hit.collider.GetComponent<BusStopInteract>();
            if (bus != null) { Show(bus.prompt); return; }
            var pc = hit.collider.GetComponent<PCInteract>();
            if (pc != null) { Show("[E] USE PC - TakeHome Task (Speed x" + (PCSystem.Instance!=null? PCSystem.Instance.GetSpeedMultiplier().ToString("0.0"):"1.0") + ")"); return; }
            var cust = hit.collider.GetComponent<CustomerInteract>();
            if (cust != null) { Show("[E] SCAN ITEM - 7/11 Shift"); return; }
            var school = hit.collider.GetComponent<SchoolDoorInteract>();
            if (school != null) { Show("[E] ENTER SCHOOL - Lecture 10:30 / Lab 13:00"); return; }
        }
        Hide();
    }
    void Show(string t){ if(promptText!=null){ promptText.text=t; promptText.gameObject.SetActive(true);} }
    void Hide(){ if(promptText!=null) promptText.gameObject.SetActive(false); }
}
