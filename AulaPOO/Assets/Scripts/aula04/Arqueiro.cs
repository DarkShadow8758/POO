using UnityEngine;

public class Arqueiro : Player
{
    private int flechas;

    public Arqueiro(string nome, int vida, int flechas) : base(nome, vida)
    {
        this.flechas = flechas;
    }

    public void AtirarFlecha()
    {
        if (flechas > 0)
        {
            flechas--;
            Debug.Log($"{GetNome()} atirou uma flecha! Flechas restantes: {flechas}");
        }
        else
        {
            Debug.Log($"{GetNome()} está sem flechas!");
        }
    }
}