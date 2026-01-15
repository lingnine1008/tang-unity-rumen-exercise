 using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    //…Ë÷√—”≥Ÿ ±º‰
    public float time = 2;
    // Start is called before the first frame update
    void Start()
    {
        Destroy(this.gameObject,time);    

    }

}
