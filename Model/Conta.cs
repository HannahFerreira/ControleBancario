using System;
using System.Collections.Generic;
using System.Text;

namespace ControleBancario.Model;

public class Conta
{
    public string Titular { get; set; }
    public double Saldo { get; protected set; }

   
    public Conta(string titular, double saldo)
    {
        Titular = titular;
        Saldo = saldo;
    }

    
    public Conta(string titular)
    {
        Titular = titular;
        Saldo = 10.0;
    }

    public virtual void Depositar(double valor)
    {
        Saldo += valor;
    }

    public virtual void Sacar(double valor)
    {
        if (valor <= Saldo)
        {
            Saldo -= valor;
        }
    }

    public void Transferir(Conta destino, double valor)
    {
        if (valor <= Saldo)
        {
            Sacar(valor);
            destino.Depositar(valor);
        }
    }
}