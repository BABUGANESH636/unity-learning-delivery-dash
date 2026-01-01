using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class Driver : MonoBehaviour
{
    [SerializeField]
    float moveSpeed = 5f;
    [SerializeField]
    float steerSpeed = 200f;
    [SerializeField]
    float speedMultiplier = 2f;
    float moveAmount;
    float steerAmount;
    private bool isBoosted = false;


    private bool hasPackage;
    private ParticleSystem _particleSystem;

    private UIManager _uiManager;

private PairSpawner _pairSpawner;





    void Start()
    {
        _particleSystem = GetComponent<ParticleSystem>();
        _uiManager = GameObject.Find("Canvas").GetComponent<UIManager>();
        _pairSpawner = FindAnyObjectByType<PairSpawner>();
        _pairSpawner.SpawnPair();
        _pairSpawner.StartAutoSpawn(10f);



    }

    void Update()
    {
        float move = 0f;
        float steer = 0f;
        if (Keyboard.current.wKey.isPressed)
        {
            move = 1f;
        }

        else if (Keyboard.current.sKey.isPressed)
        {
            move = -1f;
        }


        if (Keyboard.current.aKey.isPressed)
        {
            steer = 1f; 
        }

        else if (Keyboard.current.dKey.isPressed)
        {
            steer = -1f;
        }

        float currentMultiplier = isBoosted ? speedMultiplier : 1f;

        moveAmount = move * moveSpeed * currentMultiplier * Time.deltaTime;
        steerAmount = steer * steerSpeed * Time.deltaTime;

        transform.Translate(0, moveAmount, 0);
        transform.Rotate(0, 0, steerAmount);

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Package") && hasPackage == false)
        {
            hasPackage = true;
            Debug.Log("Package Picked up !");
            _uiManager.ShowCollectedText(1f);
            _particleSystem.Play();
            Destroy(other.gameObject, 0.3f);
        }

        if (other.CompareTag("Customer") && hasPackage == true)
        {
            hasPackage = false;
            Debug.Log("Package Delivered !");
            _uiManager.ShowDeliveredText(1f);
            _particleSystem.Stop();
            Destroy(other.gameObject, 0.3f);
        }

        if (other.CompareTag("SpeedBoost"))
        {
            Debug.Log("Speed Boost Activated !");
            StartCoroutine(SpeedBoost());
            _uiManager.ShowBoostText(5f);
            Destroy(other.gameObject, 0.3f);
        }

    }

    IEnumerator SpeedBoost()
    {
        isBoosted = true;
        yield return new WaitForSeconds(5f);
        isBoosted = false;
    }

}
