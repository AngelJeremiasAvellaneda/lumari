
using System;
using UnityEngine;

public enum AnimacionNPC
{
    Idle,
    Hablar,
    Reaccion,
    Salto
}

[Serializable]
public class DialogoNPC
{
    [TextArea(2, 5)]
    public string texto;

    public AnimacionNPC animacion = AnimacionNPC.Hablar;
}
