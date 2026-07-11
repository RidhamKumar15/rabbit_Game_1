using System;
using UnityEngine;

public class Player : MonoBehaviour
{

    public FixedJoystick Joystick;
    public float movement;

    float hInput, vInput;
    int score = 0;

    public GameObject winText;

    public int winScore;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        hInput = Joystick.Horizontal * movement;
        vInput = Joystick.Vertical * movement;

        transform.Translate(hInput,vInput,0) ;

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if(collision.gameObject.tag == "Carrot")
        {
            score++;
            Destroy(collision.gameObject);
        }
        if(score >= winScore)
        {
            winText.SetActive(true);
        }
        
    }
}
