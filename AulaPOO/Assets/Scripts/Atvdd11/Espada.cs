using UnityEngine;

public class Espada : Arma, IArmaDeCorte
{
    public Espada(string nome, int dano) : base(nome, dano)
    {
    }

    public override void Usar()
    {
        Cortar();
        Debug.Log($"Usando a espada {Nome}: causou {Dano} de dano.");
    }

    public void Cortar()
    {
        Debug.Log($"A espada {Nome} realizou um corte giratorio!");
    }
}
