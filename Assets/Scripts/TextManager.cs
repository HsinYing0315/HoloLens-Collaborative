using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TextManager : MonoBehaviour
{
    public static TextManager instance;
    public TMP_Text _text;
    // Start is called before the first frame update
    void Awake()
    {
        instance = this;
    }
    void Start()
    {
        _text.text = "Waiting for input...";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void UpdateText(string newText)
    {
        _text.text = newText;
    }
}
