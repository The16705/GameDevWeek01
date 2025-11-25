using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class items : MonoBehaviour
{
    GameObject snake;
    GameObject buntut;
    

 private void Awake()
 {
 snake = GameObject.Find("snake");
 }
 private void OnTriggerEnter(Collider other)
 {
    Debug.Log("kena: " + other.gameObject.name);
    snake.SendMessage("tambah_panjang_snake");
    Destroy(this.gameObject);
 }
 }

