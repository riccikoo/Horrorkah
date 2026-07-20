using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    private Component objekTerdekat; 
    private PlayerInventory playerInventory; 

    void Start()
    {
        playerInventory = GetComponentInParent<PlayerInventory>();
    }

    void OnTriggerEnter(Collider other)
    {
        // Pengecekan Pintu secara mandiri
        if (other.CompareTag("Pintu"))
        {
            Pintu scriptPintu = other.GetComponent<Pintu>();
            if (scriptPintu != null)
            {
                objekTerdekat = scriptPintu;
                scriptPintu.UpdateTextUI(playerInventory); 
                scriptPintu.intText.SetActive(true);
            }
        }
        // Pengecekan Pickup (Senter atau Kunci) secara mandiri
        else if (other.CompareTag("Pickup"))
        {
            // Cek apakah ini Senter
            SenterPickup scriptSenter = other.GetComponent<SenterPickup>();
            if (scriptSenter != null)
            {
                objekTerdekat = scriptSenter;
                scriptSenter.UpdateTextUI();
                scriptSenter.intText.SetActive(true);
            }

            // Cek apakah ini Kunci
            KunciPickup scriptKunci = other.GetComponent<KunciPickup>();
            if (scriptKunci != null)
            {
                objekTerdekat = scriptKunci;
                scriptKunci.UpdateTextUI();
                scriptKunci.intText.SetActive(true);
            }
        }
    }

    void Update()
    {
        if (objekTerdekat != null)
        {
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (objekTerdekat is Pintu pintu)
                {
                    pintu.InteractPintu(playerInventory); 
                }
                else if (objekTerdekat is SenterPickup senter)
                {
                    senter.InteractPintu();
                    objekTerdekat = null;
                }
                else if (objekTerdekat is KunciPickup kunci)
                {
                    kunci.AmbilKunci(playerInventory); 
                    objekTerdekat = null; // Langsung di-nullkan karena objek kuncinya hancur
                }
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Pintu") || other.CompareTag("Pickup"))
        {
            if (objekTerdekat != null)
            {
                if (objekTerdekat is Pintu pintu) pintu.intText.SetActive(false);
                else if (objekTerdekat is SenterPickup senter) senter.intText.SetActive(false);
                else if (objekTerdekat is KunciPickup kunci) kunci.intText.SetActive(false);
                
                objekTerdekat = null;
            }
        }
    }
}