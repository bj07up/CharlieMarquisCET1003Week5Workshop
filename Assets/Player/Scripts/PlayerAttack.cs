using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerAttack : MonoBehaviour
{
    Transform gunTransform;
    float range = 100f;

    [SerializeField]
    float rawDamage = 10f;

    PlayerInput playerInput;
    InputAction attackAction;
    InputAction nextAction;

    void Start()
    {
        gunTransform = gameObject.transform.Find("Gun");
    }

    void OnEnable()
    {
        playerInput = GetComponent<PlayerInput>();
        var map = playerInput.currentActionMap;
        attackAction = map.FindAction("Attack", true);
        nextAction = map.FindAction("Next", true);
    }

    void Update()
    {
        if (!MenuControls.IsGamePaused)
        {
            FireGun();
        }
    }
    
    void FireGun()
    {
        if (attackAction.triggered)
        {
            LayerMask mask = ~LayerMask.GetMask("Player");
            Ray ray = new Ray(gunTransform.transform.position, gunTransform.transform.forward);
            RaycastHit raycastHit;
            Debug.DrawRay(gunTransform.transform.position, gunTransform.transform.forward * 6,Color.magenta, 1f);
            if (Physics.Raycast(ray, out raycastHit, range, mask))
            {
                if (raycastHit.transform != null)
                {
                    raycastHit.collider.SendMessageUpwards("Hit", rawDamage, SendMessageOptions.DontRequireReceiver);
                }
            }
            else
            {
                Debug.Log("NO RAYCAST");
            }
        }

    }
}
