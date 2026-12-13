using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Node : MonoBehaviour
{
    public GameObject NodeLight;
    public Color HoverColor;
    private Color startColor;
    private Renderer renderer;
    private GameObject turret;
    void Start()
    {
        NodeLight.SetActive(false);
        renderer  = GetComponent<Renderer>();
        startColor = renderer.material.color;
    }
    private void OnMouseEnter()
    {
        NodeLight.transform.position = transform.position + Vector3.up;
        NodeLight.SetActive(true);
        renderer.material.color = HoverColor;
        renderer.material.EnableKeyword("_EMISSION");
        renderer.material.SetColor("_EmissionColor", HoverColor);
    }
    private void OnMouseDown()
    {
        if (turret != null)
        {
            Debug.Log("Турель уже построена");
            return;
        }
        GameObject turretToBuild = BuildMananger.Instance.GetTurretToBuild();
        turret=Instantiate(turretToBuild,transform.position, transform.rotation);
        
    }
    private void OnMouseExit()
    {
        NodeLight.SetActive(false);
        renderer.material.color = startColor;
        renderer.material.DisableKeyword("_EMISSION");
    }
}