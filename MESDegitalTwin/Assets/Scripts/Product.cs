using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Product : MonoBehaviour
{
    [Header("Product Information")]

    [SerializeField] private string lotId;
    [SerializeField] private string productCode;

    public string LotId => lotId;
    public string ProductCode => productCode;

    public void Initialize(string lotId, string productCode)
    {
        this.lotId = lotId;
        this.productCode = productCode;

        gameObject.name = lotId;

        Debug.Log($"[Product] Created : {lotId}");
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
