using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConveyorController : MonoBehaviour
{
    [Header("Conveyor Settings")]

    [SerializeField] private ProductSpawner productSpawner;
    [SerializeField] private Transform exitPoint;
    [SerializeField] private float moveSpeed = 0.5f;

    private Product currentProduct;
    private bool isRunning;

    private float fixedY;

    public bool IsRunning => isRunning;

    private void Start()
    {
        currentProduct = productSpawner.SpawnProduct();

        fixedY = currentProduct.transform.position.y;

        StartConveyor();
    }

    private void Update()
    {
        if (!isRunning || currentProduct == null)
        {
            return;
        }

        Vector3 targetPosition = new Vector3(
            exitPoint.position.x,
            fixedY,
            exitPoint.position.z
        );

        Vector3 nextPosition = Vector3.MoveTowards(
            currentProduct.transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        nextPosition.y = fixedY;

        currentProduct.transform.position = nextPosition;

        if (Vector3.Distance(
            currentProduct.transform.position,
            targetPosition) <= 0.01f)
        {
            StopConveyor();

            Debug.Log($"[Conveyor] Complete : {currentProduct.LotId}");
        }
    }

    public void StartConveyor()
    {
        isRunning = true;

        Debug.Log("[Conveyor] START");
    }

    public void StopConveyor()
    {
        isRunning = false;

        Debug.Log("[Conveyor] STOP");
    }

}
