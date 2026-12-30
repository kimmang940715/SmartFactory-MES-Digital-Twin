using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProductSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]

    [SerializeField] private Product productPrefab;
    [SerializeField] private Transform spawnPoint;

    [SerializeField] private string productCode = "BAT_MODULE_001";

    private int lotSequence = 0;

    public Product SpawnProduct()
    {
        lotSequence++;

        string lotId = $"LOT{DateTime.Now:yyyyMMdd}{lotSequence:D6}";

        Product product = Instantiate(
            productPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        product.Initialize(lotId, productCode);

        return product;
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
