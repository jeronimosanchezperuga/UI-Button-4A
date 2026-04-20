using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TMP_InputField input_IngresoNumero;
    public TextMeshProUGUI txtCuadradoNumero;

    // Start is called before the first frame update
    void Start()
    {
        txtCuadradoNumero.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowSquare()
    {
        txtCuadradoNumero.gameObject.SetActive(true);
    }
}
