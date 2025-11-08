using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// LookAround
public class Zadanie_4 : MonoBehaviour
{
    // ruch wokół osi Y będzie wykonywany na obiekcie gracza, więc
    // potrzebna nam referencja do niego (konkretnie jego komponentu Transform)
    public Transform player;

    public float sensitivity = 200f;
    float xRotation = 0f;       // aktualna rotacja wokół osi X kamery

    void Start()
    {
        // zablokowanie kursora na środku ekranu, oraz ukrycie kursora
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        // pobieramy wartości dla obu osi ruchu myszy
        float mouseXMove = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseYMove = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        // wykonujemy rotację wokół osi Y
        player.Rotate(Vector3.up * mouseXMove);

        // a dla osi X obracamy kamerę dla lokalnych koordynatów
        // -mouseYMove aby uniknąć efektu mouse inverse
        // transform.Rotate(new Vector3(-mouseYMove, 0f, 0f), Space.Self);

        // obliczenie nowej rotacji z ewentualną korektą wartości w granicach od -90 do 90 stopni
        float newXRotation = xRotation - mouseYMove;
        newXRotation = Mathf.Clamp(newXRotation, -90f, 90f);

        // przyrost rotacji o wartość różnicy uwzględniającej nieprzekraczanie granic
        transform.Rotate(new Vector3(newXRotation - xRotation, 0f, 0f), Space.Self);

        // zapamiętanie aktualnej rotacji
        xRotation = newXRotation;        
    }
}