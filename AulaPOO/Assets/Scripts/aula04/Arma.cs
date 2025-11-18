using UnityEngine;

public abstract class Arma
{
    public string Nome { get; protected set; }
    public int Dano { get; protected set; }

    public Arma(string nome, int dano)
    {
        Nome = nome;
        Dano = dano;
    }

    public abstract void Usar();
}
