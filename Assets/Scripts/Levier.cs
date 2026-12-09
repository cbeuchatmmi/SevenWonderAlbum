using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(HingeJoint))]
[RequireComponent(typeof(XRGrabInteractable))]
public class Levier : MonoBehaviour
{
    enum Etat { Stop, Vitesse1, Vitesse2 }

    [SerializeField] float seuil = 15f;
    [SerializeField] float angleMax = 30f;
    [SerializeField] float forceRessort = 200f;
    [SerializeField] float amortissement = 20f;
    [SerializeField] bool inverserSens = false; 

    HingeJoint hinge;
    XRGrabInteractable grab;
    bool estSaisi;
    float dernierAngleTenu;
    Etat etatAffiche = (Etat)(-1);

    float angleInitial;

    float Angle
    {
        get
        {
            float a = Mathf.DeltaAngle(angleInitial, transform.localEulerAngles.x);
            return inverserSens ? -a : a;
        }
    }
    void Awake()
    {
        hinge = GetComponent<HingeJoint>();
        grab = GetComponent<XRGrabInteractable>();
        angleInitial = Mathf.DeltaAngle(0f, transform.localEulerAngles.x);
    }

    void OnEnable()
    {
        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    void OnDisable()
    {
        grab.selectEntered.RemoveListener(OnGrab);
        grab.selectExited.RemoveListener(OnRelease);
    }

    void Update()
    {
        if (estSaisi)
        {
            dernierAngleTenu = Angle;
        }
        AppliquerEtat(CalculerEtat(Angle));
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        estSaisi = true;
        hinge.useSpring = false;
    }

    void OnRelease(SelectExitEventArgs args)
    {
        estSaisi = false;

        float cible = dernierAngleTenu <= -seuil ? -angleMax : 0f;
        Debug.Log($"Lâcher : dernier angle tenu = {dernierAngleTenu:F1}, cible = {cible}");

        JointSpring spring = hinge.spring;
        spring.spring = forceRessort;
        spring.damper = amortissement;
        spring.targetPosition = inverserSens ? -cible : cible;
        hinge.spring = spring;
        hinge.useSpring = true;
    }

    Etat CalculerEtat(float angle)
    {
        if (angle >= seuil) return Etat.Vitesse2;
        if (angle <= -seuil) return Etat.Stop;
        return Etat.Vitesse1;
    }

    void AppliquerEtat(Etat etat)
    {
        if (etat == etatAffiche) return;
        etatAffiche = etat;

        switch (etat)
        {
            case Etat.Stop:     Debug.Log("Véhicule Stop"); break;
            case Etat.Vitesse1: Debug.Log("Véhicule Vitesse x1"); break;
            case Etat.Vitesse2: Debug.Log("Véhicule Vitesse x2"); break;
        }
        
    }
}