using UnityEngine;

public class Revolver : Arma, IArmaFogo
{
    public Revolver(string nome, int dano) : base(nome, dano)
    {
    }

    public override void Usar()
    {
        Atirar();
        Debug.Log($"Usando a arma {Nome}: causou {Dano} de dano.");
    }

    public void Atirar()
    {
        Debug.Log($"A arma {Nome} disparou um tiro! Bang!");
    }
}
